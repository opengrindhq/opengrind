package com.example.clinic.model;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.OrderBy;

@Entity
public class Doctor {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @OneToOne(optional = false)
    @JoinColumn(name = "user_id", nullable = false, unique = true)
    private User user;

    @Column(nullable = false, length = 60)
    private String specialty;

    @Column(length = 20)
    private String room;

    /** The length of every appointment with this doctor. */
    @Column(nullable = false)
    private int slotMinutes;

    @Column(nullable = false, precision = 10, scale = 2)
    private BigDecimal consultationFee;

    @OneToMany(mappedBy = "doctor", cascade = CascadeType.ALL, orphanRemoval = true)
    @OrderBy("dayOfWeek ASC, startTime ASC")
    private List<WorkingHours> workingHours = new ArrayList<>();

    protected Doctor() {
    }

    public Doctor(User user, String specialty, String room, int slotMinutes, BigDecimal consultationFee) {
        this.user = user;
        this.specialty = specialty;
        this.room = room;
        this.slotMinutes = slotMinutes;
        this.consultationFee = consultationFee;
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

    public String getSpecialty() {
        return specialty;
    }

    public String getRoom() {
        return room;
    }

    public int getSlotMinutes() {
        return slotMinutes;
    }

    public BigDecimal getConsultationFee() {
        return consultationFee;
    }

    public List<WorkingHours> getWorkingHours() {
        return workingHours;
    }

    public void replaceWorkingHours(List<WorkingHours> hours) {
        workingHours.clear();
        for (WorkingHours block : hours) {
            block.setDoctor(this);
            workingHours.add(block);
        }
    }
}
