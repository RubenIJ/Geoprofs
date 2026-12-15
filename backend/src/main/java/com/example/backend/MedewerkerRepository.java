package com.example.backend;

import org.springframework.data.jpa.repository.JpaRepository;
import java.util.Optional;

// Verbinding met de database voor medewerker
public interface MedewerkerRepository extends JpaRepository<Medewerker, Long> {

    // Zoekt de email
import com.example.backend.auth.Medewerker;
import org.springframework.data.jpa.repository.JpaRepository;
import java.util.Optional;

public interface MedewerkerRepository extends JpaRepository<Medewerker, Long> {

    Optional<Medewerker> findByEmailIgnoreCase(String email);
}