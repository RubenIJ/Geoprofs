package com.example.backend.auth;

import com.example.backend.MedewerkerRepository;
import org.springframework.stereotype.Service;
import java.util.Optional;

@Service
public class ToegangControleService {

    private static final int MANAGER_ROL_ID = 1;

    private final MedewerkerRepository medewerkerRepository;

    public ToegangControleService(MedewerkerRepository medewerkerRepository) {
        this.medewerkerRepository = medewerkerRepository;
    }

    public ToegangControleResponse controleerManagerEnAfdeling(String email) {
        if (email == null || email.isBlank()) {
            return new ToegangControleResponse(
                    null, null, false, false, "E-mailadres ontbreekt."
            );
        }

        Optional<Medewerker> optMedewerker = medewerkerRepository.findByEmailIgnoreCase(email.trim());

        if (optMedewerker.isEmpty()) {
            return new ToegangControleResponse(
                    null, null, false, false, "Medewerker niet gevonden."
            );
        }

        Medewerker medewerker = optMedewerker.get();
        Integer rolId = medewerker.getRolId();
        Integer afdelingId = medewerker.getAfdelingId();

        if (rolId == null || afdelingId == null) {
            return new ToegangControleResponse(
                    rolId, afdelingId, false, false, "Rol of afdeling ontbreekt."
            );
        }

        boolean isManager = rolId == MANAGER_ROL_ID;
        if (!isManager) {
            return new ToegangControleResponse(
                    rolId, afdelingId, false, false, "Alleen managers hebben toegang."
            );
        }

        return new ToegangControleResponse(
                rolId, afdelingId, true, true, "Toegang toegestaan."
        );
    }
}
