package com.example.backend.response;

public record ToegangControleResponse(
        Integer rolId,
        Integer afdelingId,
        boolean isManager,
        boolean toegangToegestaan,
        String melding
) {}
