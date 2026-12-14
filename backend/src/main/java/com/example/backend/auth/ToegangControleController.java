package com.example.backend.auth;

import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("/api/auth")
public class ToegangControleController {

    private final ToegangControleService toegangControleService;

    public ToegangControleController(ToegangControleService toegangControleService) {
        this.toegangControleService = toegangControleService;
    }

    public record EmailRequest(String email) {}

    @PostMapping("/controleer-manager")
    public ResponseEntity<ToegangControleResponse> controleerManager(@RequestBody EmailRequest request) {
        ToegangControleResponse response =
                toegangControleService.controleerManagerEnAfdeling(request != null ? request.email() : null);

        if (!response.toegangToegestaan()) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(response);
        }

        return ResponseEntity.ok(response);
    }
}