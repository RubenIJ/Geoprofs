package com.example.backend;

import org.springframework.data.jpa.repository.JpaRepository;
import java.util.Optional;

// Verbinding met de database voor medewerker
public interface MedewerkerRepository extends JpaRepository<Medewerker, Long> {

      // Zoekt de email
    Optional<Medewerker> findByEmailIgnoreCase(String email);
}
