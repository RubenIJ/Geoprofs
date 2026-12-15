package com.example.backend.service;

import com.example.backend.MedewerkerRepository;
import com.example.backend.Medewerker;
import com.example.backend.response.ToegangControleResponse;
import org.springframework.stereotype.Service;
import java.util.Optional;

@Service
public class ToegangControleService {

    private static final int MANAGER_ROL_ID = 1;

    private final MedewerkerRepository medewerkerRepository;

    // Krijgt de repository en onthoudt hem
    public ToegangControleService(MedewerkerRepository medewerkerRepository) {
        this.medewerkerRepository = medewerkerRepository;
    }

    // Checkt of de persoon manager is
    public ToegangControleResponse controleerManagerEnAfdeling(String email) {

        // Checkt of er een mail is
        if (email == null || email.isBlank()) {
            return new ToegangControleResponse(
                    null, null, false, false, "E-mailadres ontbreekt."
            );
        }

        // Zoekt de medewerker in de database
        Optional<Medewerker> optMedewerker = medewerkerRepository.findByEmailIgnoreCase(email.trim());

        // Bestaat de medewerker
        if (optMedewerker.isEmpty()) {
            return new ToegangControleResponse(
                    null, null, false, false, "Medewerker niet gevonden."
            );
        }

        // Haalt de medewerker en zijn rol en afdeling eruit
        Medewerker medewerker = optMedewerker.get();
        Integer rolId = medewerker.getRolId();
        Integer afdelingId = medewerker.getAfdelingId();

        // Is alles ingevuld
        if (rolId == null || afdelingId == null) {
            return new ToegangControleResponse(
                    rolId, afdelingId, false, false, "Rol of afdeling ontbreekt."
            );
        }

        // Is de persoon manager
        boolean isManager = rolId == MANAGER_ROL_ID;
        if (!isManager) {
            return new ToegangControleResponse(
                    rolId, afdelingId, false, false, "Alleen managers hebben toegang."
            );
        }

        // Alles klopt, krijg toegang
        return new ToegangControleResponse(
                rolId, afdelingId, true, true, "Toegang toegestaan."
        );
    }
}
