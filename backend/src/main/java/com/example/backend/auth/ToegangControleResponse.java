package com.example.backend.auth;

public record ToegangControleResponse(
        Integer rolId,
        Integer afdelingId,
        boolean isManager,
        boolean toegangToegestaan,
        String melding
) {}
