// src/auth/Auth.test.jsx
import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import Auth from './Auth';
import { supabase } from '../supabase';

const mockNavigate = vi.fn();
vi.mock('react-router-dom', () => ({ useNavigate: () => mockNavigate }));
vi.mock('../hooks/useSession', () => ({ useSession: () => ({ session: null, loading: false }) }));

vi.mock('../supabase', () => ({
  supabase: {
    auth: { signInWithPassword: vi.fn() },
    from: vi.fn(),
  },
}));

describe('Auth', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('logt in, slaat user op en gaat naar /verlof', async () => {
    const user = { id: 1, user_id: '123', naam: 'Ty' };

    // Nep-reactie van Supabase login + medewerkers-tabel
    supabase.auth.signInWithPassword.mockResolvedValue({ data: { user: { id: '123' } }, error: null });
    supabase.from.mockReturnValue({
      select: () => ({ eq: () => ({ maybeSingle: () => ({ data: user, error: null }) }) }),
    });

    render(<Auth />);

    // Formulier invullen en versturen
    fireEvent.change(screen.getByPlaceholderText('jij@geoprofs.nl'), { target: { value: 'sigmaty@werk.nl' } });
    fireEvent.change(screen.getByPlaceholderText('••••••••'), { target: { value: 'banaan' } });
    fireEvent.click(screen.getByRole('button', { name: 'Inloggen' }));

    // Check resultaat
    await waitFor(() => {
      expect(localStorage.getItem('geoprofs_user')).toBe(JSON.stringify(user));
      expect(mockNavigate).toHaveBeenCalledWith('/verlof');
    });
  });
});