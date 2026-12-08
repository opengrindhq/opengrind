package com.example.clinic.model;

import java.time.LocalDate;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;

@Entity
public class Patient {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @OneToOne(optional = false)
    @JoinColumn(name = "user_id", nullable = false, unique = true)
    private User user;

    private LocalDate dateOfBirth;

    @Column(length = 32)
    private String phone;

    /** The insurer's name, or null for a patient who pays everything. */
    @Column(length = 80)
    private String insurer;

    /** The share of each invoice, after any discount, that the insurer pays: 0 to 100. */
    @Column(nullable = false)
    private int insuranceCoverPercent;

    protected Patient() {
    }

    public Patient(User user, LocalDate dateOfBirth, String phone) {
        this.user = user;
        this.dateOfBirth = dateOfBirth;
        this.phone = phone;
    }

    public Long getId() {
        return id;
    }

    public User getUser() {
        return user;
    }

    public String getFullName() {
        return user.getFullName();
    }

    public LocalDate getDateOfBirth() {
        return dateOfBirth;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getInsurer() {
        return insurer;
    }

    public int getInsuranceCoverPercent() {
        return insuranceCoverPercent;
    }

    public void setInsurance(String insurer, int coverPercent) {
        this.insurer = insurer;
        this.insuranceCoverPercent = insurer == null ? 0 : coverPercent;
    }
}
