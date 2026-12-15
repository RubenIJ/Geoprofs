package com.example.backend.controller;

import com.example.backend.response.ToegangControleResponse;
import com.example.backend.service.ToegangControleService;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

// Ontvangt request, geeft JSON terug
@RestController

// Elke URL in deze class begint hiermee
@RequestMapping("/api/auth")
public class ToegangControleController {

    private final ToegangControleService toegangControleService;

    // Krijgt de service en onthoudt hem
    public ToegangControleController(ToegangControleService toegangControleService) {
        this.toegangControleService = toegangControleService;
    }

    //  Verwacht een email
    public record EmailRequest(String email) {
    }

    // Antwoord op post request
    @PostMapping("/controleer-manager")
    public ResponseEntity<ToegangControleResponse> controleerManager(@RequestBody EmailRequest request) {

// Vraagt aan de service of persoon manager is
        ToegangControleResponse response =
                toegangControleService.controleerManagerEnAfdeling(request != null ? request.email() : null);

// Geen toegang dan een 403
        if (!response.toegangToegestaan()) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(response);
        }

// anders 200
        return ResponseEntity.ok(response);
    }
}