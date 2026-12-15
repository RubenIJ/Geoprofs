package com.example.backend;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

// Vertaalt een rij uit de database naar een Java-object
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