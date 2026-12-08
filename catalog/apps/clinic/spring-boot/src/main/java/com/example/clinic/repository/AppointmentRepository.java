package com.example.clinic.repository;

import java.time.LocalDateTime;
import java.util.List;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;

public interface AppointmentRepository extends JpaRepository<Appointment, Long> {

    /** The doctor's visits that aren't cancelled and share some time with [start, end). */
    @Query("""
            select a from Appointment a
            where a.doctor.id = :doctorId
              and a.status <> com.example.clinic.model.AppointmentStatus.CANCELLED
              and a.startsAt < :end and a.endsAt > :start
            """)
    List<Appointment> findDoctorOverlaps(Long doctorId, LocalDateTime start, LocalDateTime end);

    /** The patient's visits, with any doctor, that aren't cancelled and share some time with [start, end). */
    @Query("""
            select a from Appointment a
            where a.patient.id = :patientId
              and a.status <> com.example.clinic.model.AppointmentStatus.CANCELLED
              and a.startsAt < :end and a.endsAt > :start
            """)
    List<Appointment> findPatientOverlaps(Long patientId, LocalDateTime start, LocalDateTime end);

    @EntityGraph(attributePaths = {"doctor", "doctor.user"})
    Page<Appointment> findByPatientId(Long patientId, Pageable pageable);

    @EntityGraph(attributePaths = {"patient", "patient.user"})
    List<Appointment> findByDoctorIdAndStartsAtGreaterThanEqualAndStartsAtLessThanOrderByStartsAt(
            Long doctorId, LocalDateTime from, LocalDateTime to);

    List<Appointment> findByStatus(AppointmentStatus status);

    long countByPatientIdAndStatus(Long patientId, AppointmentStatus status);

    long countByPatientIdAndStatusAndLateCancellationTrue(Long patientId, AppointmentStatus status);

    long countByPatientIdAndStatusAndStartsAtGreaterThanEqual(Long patientId, AppointmentStatus status,
            LocalDateTime from);

    /** No-shows and late cancellations that started in [from, to), with their doctors. */
    @Query("""
            select a from Appointment a join fetch a.doctor d join fetch d.user
            where a.startsAt >= :from and a.startsAt < :to
              and (a.status = com.example.clinic.model.AppointmentStatus.NO_SHOW or a.lateCancellation = true)
            order by a.startsAt
            """)
    List<Appointment> findMissed(LocalDateTime from, LocalDateTime to);

    @Query("""
            select a.status as status, count(a) as total from Appointment a
            where a.startsAt >= :from and a.startsAt < :to
            group by a.status
            """)
    List<StatusCount> countByStatusBetween(LocalDateTime from, LocalDateTime to);

    interface StatusCount {
        AppointmentStatus getStatus();

        long getTotal();
    }
}
