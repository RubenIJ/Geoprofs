package com.example.backend.auth;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "medewerkers")
public class Medewerker {

    @Id
    private Long id;

    @Column(name = "email", nullable = false)
    private String email;

    @Column(name = "rol_id")
    private Integer rolId;

    @Column(name = "afdeling_id")
    private Integer afdelingId;

    public Long getId() {
        return id;
    }

    public Integer getRolId() {
        return rolId;
    }

    public Integer getAfdelingId() {
        return afdelingId;
    }
}