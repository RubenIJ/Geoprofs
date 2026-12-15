import FullCalendar from '@fullcalendar/react';
import dayGridPlugin from '@fullcalendar/daygrid';
import React, { useEffect, useState } from 'react';
import { supabase } from '../supabase';

export default function Teamoverzicht() {
  const [calendarEvents, setCalendarEvents] = useState([]);
  const [afdelingId, setAfdelingId] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    async function haalTeamVerlofOp() {
      try {
        setLoading(true);
        setError(null);

        // 1. Haal ingelogde gebruiker op
        const { data: authData, error: authError } = await supabase.auth.getUser();
        if (authError) throw authError;
        if (!authData?.user) throw new Error('Je bent niet ingelogd.');

        // 2. Zoek de huidige medewerker op via user_id om de afdeling_id te krijgen
        const { data: huidigeMedewerker, error: medewerkerError } = await supabase
          .from('medewerkers')
          .select('id, afdeling_id')
          .eq('user_id', authData.user.id)
          .single();

        if (medewerkerError) throw medewerkerError;
        if (!huidigeMedewerker?.afdeling_id) {
          throw new Error('Geen afdeling gekoppeld aan je medewerkerprofiel.');
        }

        setAfdelingId(huidigeMedewerker.afdeling_id);

        // 3. Haal alle medewerkers op binnen dezelfde afdeling
        const { data: teamLeden, error: teamError } = await supabase
          .from('medewerkers')
          .select('id, voornaam, achternaam')
          .eq('afdeling_id', huidigeMedewerker.afdeling_id);

        if (teamError) throw teamError;

        const teamIds = teamLeden.map((lid) => lid.id);
        const namenMap = Object.fromEntries(
          teamLeden.map((lid) => [
            lid.id,
            `${lid.voornaam ?? ''} ${lid.achternaam ?? ''}`.trim() || 'Teamgenoot',
          ])
        );

        if (teamIds.length === 0) {
          setCalendarEvents([]);
          return;
        }

        // 4. Haal verlofaanvragen op van medewerkers binnen deze afdeling
        const { data: verlofData, error: verlofError } = await supabase
          .from('verlofaanvragen')
          .select(`
            id,
            startdatum,
            einddatum,
            status_id,
            medewerker_id,
            verlofredenen ( beschrijving )
          `)
          .in('medewerker_id', teamIds);

        if (verlofError) throw verlofError;

        // 5. Map naar FullCalendar events
        const events = verlofData.map((verlof) => {
          const isGoedgekeurd = verlof.status_id === 2;
          const isAfgekeurd = verlof.status_id === 3;
          const redenNaam = verlof.verlofredenen?.beschrijving || 'Verlof';
          const volledigeNaam = namenMap[verlof.medewerker_id] || 'Teamgenoot';

          const backgroundColor = isAfgekeurd
            ? '#f50b22'
            : isGoedgekeurd
              ? '#10B981'
              : '#F59E0B';

          const borderColor = isGoedgekeurd ? '#059669' : '#D97706';

          return {
            id: verlof.id,
            title: `${volledigeNaam} · ${redenNaam}`,
            start: verlof.startdatum,
            end: verlof.einddatum,
            backgroundColor,
            borderColor,
            classNames: ['rounded-md', 'px-2', 'py-1', 'shadow-sm', 'font-medium', 'text-xs'],
            extendedProps: {
              medewerkerId: verlof.medewerker_id,
              statusId: verlof.status_id,
            },
          };
        });

        setCalendarEvents(events);
      } catch (err) {
        console.error('Fout bij ophalen teamverlof:', err.message);
        setError(err.message);
      } finally {
        setLoading(false);
      }
    }

    haalTeamVerlofOp();
  }, []);

  if (loading) return <p className="p-6">Teamkalender laden...</p>;
  if (error) return <p className="p-6 text-red-600">Fout bij laden: {error}</p>;

  return (
    <div className="p-8 space-y-4">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Teamoverzicht</h1>
        {afdelingId && (
          <span className="text-sm text-gray-500">Afdeling #{afdelingId}</span>
        )}
      </div>

      <div className="bg-white p-6 rounded-xl shadow-sm border border-gray-100">
        <FullCalendar
          plugins={[dayGridPlugin]}
          initialView="dayGridWeek"
          locale="nl"
          headerToolbar={{
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridWeek,dayGridMonth',
          }}
          events={calendarEvents}
        />
      </div>
    </div>
  );
}