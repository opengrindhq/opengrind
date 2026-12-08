package com.example.clinic.repository;

import java.math.BigDecimal;
import java.time.Instant;
import java.util.Collection;
import java.util.List;
import java.util.Optional;

import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.clinic.model.Invoice;
import com.example.clinic.model.InvoiceStatus;

public interface InvoiceRepository extends JpaRepository<Invoice, Long> {

    boolean existsByAppointmentId(Long appointmentId);

    Optional<Invoice> findByAppointmentId(Long appointmentId);

    @EntityGraph(attributePaths = {"lines", "appointment", "patient", "patient.user"})
    Optional<Invoice> findWithLinesById(Long id);

    List<Invoice> findByPatientIdOrderByCreatedAtDesc(Long patientId);

    @Query("""
            select count(i) as invoices,
                   coalesce(sum(i.subtotal), 0) as subtotal,
                   coalesce(sum(i.discount), 0) as discounts,
                   coalesce(sum(i.insuranceShare), 0) as insurance,
                   coalesce(sum(i.patientDue), 0) as patientDue
            from Invoice i
            where i.status in :statuses and i.issuedAt >= :from and i.issuedAt < :to
            """)
    RevenueRow revenue(Collection<InvoiceStatus> statuses, Instant from, Instant to);

    interface RevenueRow {
        long getInvoices();

        BigDecimal getSubtotal();

        BigDecimal getDiscounts();

        BigDecimal getInsurance();

        BigDecimal getPatientDue();
    }
}
