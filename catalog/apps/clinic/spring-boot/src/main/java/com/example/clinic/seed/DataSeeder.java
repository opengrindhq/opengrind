package com.example.clinic.seed;

import java.math.BigDecimal;
import java.time.DayOfWeek;
import java.time.Instant;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.model.Appointment;
import com.example.clinic.model.Doctor;
import com.example.clinic.model.Invoice;
import com.example.clinic.model.InvoiceLine;
import com.example.clinic.model.Patient;
import com.example.clinic.model.Role;
import com.example.clinic.model.User;
import com.example.clinic.model.WorkingHours;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.DoctorRepository;
import com.example.clinic.repository.InvoiceRepository;
import com.example.clinic.repository.PatientRepository;
import com.example.clinic.repository.UserRepository;
import com.example.clinic.util.Money;

/**
 * Fixed demo data for March 2027: an admin, four doctors, six patients, a month of visits and
 * three invoices. The README lists it. The ids are stable because the database starts empty and
 * rows are inserted in this order.
 */
@Component
@ConditionalOnProperty(name = "clinic.seed.enabled", havingValue = "true", matchIfMissing = true)
public class DataSeeder implements ApplicationRunner {

    private static final Logger log = LoggerFactory.getLogger(DataSeeder.class);
    private static final Instant CREATED = Instant.parse("2027-02-20T15:00:00Z");

    private final UserRepository users;
    private final PatientRepository patients;
    private final DoctorRepository doctors;
    private final AppointmentRepository appointments;
    private final InvoiceRepository invoices;
    private final PasswordEncoder passwordEncoder;

    public DataSeeder(UserRepository users, PatientRepository patients, DoctorRepository doctors,
            AppointmentRepository appointments, InvoiceRepository invoices, PasswordEncoder passwordEncoder) {
        this.users = users;
        this.patients = patients;
        this.doctors = doctors;
        this.appointments = appointments;
        this.invoices = invoices;
        this.passwordEncoder = passwordEncoder;
    }

    @Override
    @Transactional
    public void run(ApplicationArguments args) {
        if (users.count() > 0) {
            return;
        }
        String adminHash = passwordEncoder.encode("admin-pass-1");
        String doctorHash = passwordEncoder.encode("doctor-pass-1");
        String patientHash = passwordEncoder.encode("patient-pass-1");

        users.save(new User("admin@clinic.test", adminHash, "Front Desk", Role.ADMIN, CREATED));

        Doctor okafor = doctor("maya.okafor@clinic.test", doctorHash, "Dr Maya Okafor", "General practice", "1", 30,
                "80.00", hours(LocalTime.of(9, 0), LocalTime.of(12, 0), DayOfWeek.MONDAY, DayOfWeek.TUESDAY,
                        DayOfWeek.WEDNESDAY, DayOfWeek.THURSDAY, DayOfWeek.FRIDAY));
        Doctor lindqvist = doctor("tomas.lindqvist@clinic.test", doctorHash, "Dr Tomas Lindqvist", "Dermatology",
                "2", 30, "120.00", hours(LocalTime.of(13, 0), LocalTime.of(17, 0), DayOfWeek.MONDAY,
                        DayOfWeek.WEDNESDAY));
        Doctor raman = doctor("priya.raman@clinic.test", doctorHash, "Dr Priya Raman", "Paediatrics", "3", 20,
                "90.00", hours(LocalTime.of(9, 0), LocalTime.of(13, 0), DayOfWeek.TUESDAY, DayOfWeek.THURSDAY));
        Doctor vale = doctor("henrik.vale@clinic.test", doctorHash, "Dr Henrik Vale", "Physiotherapy", "4", 45,
                "70.00", hours(LocalTime.of(14, 0), LocalTime.of(17, 0), DayOfWeek.MONDAY, DayOfWeek.TUESDAY,
                        DayOfWeek.WEDNESDAY, DayOfWeek.THURSDAY));

        Patient ana = patient("ana.silva@clinic.test", patientHash, "Ana Silva", "1988-04-12", "Bluefield Health", 80);
        Patient ben = patient("ben.carter@clinic.test", patientHash, "Ben Carter", "1975-11-02", null, 0);
        Patient chloe = patient("chloe.nguyen@clinic.test", patientHash, "Chloe Nguyen", "1992-07-23",
                "Harbor Mutual", 50);
        Patient david = patient("david.mensah@clinic.test", patientHash, "David Mensah", "1969-01-30", null, 0);
        Patient elena = patient("elena.rossi@clinic.test", patientHash, "Elena Rossi", "2001-09-14",
                "Bluefield Health", 80);
        Patient farid = patient("farid.haddad@clinic.test", patientHash, "Farid Haddad", "1983-05-05",
                "Harbor Mutual", 50);

        // 1-6: the first week of March.
        Appointment a1 = visit(okafor, ana, "2027-03-01T09:00", "Persistent cough");
        a1.complete("Prescribed rest and fluids");
        Appointment a2 = visit(okafor, ben, "2027-03-01T09:30", "Blood pressure check");
        a2.complete(null);
        Appointment a3 = visit(lindqvist, chloe, "2027-03-01T13:00", "Rash on forearm");
        a3.complete(null);
        Appointment a4 = visit(raman, david, "2027-03-02T09:00", "Child's vaccination");
        a4.markNoShow("No answer on the phone");
        Appointment a5 = visit(okafor, elena, "2027-03-03T10:00", "Sore throat");
        a5.cancel(Instant.parse("2027-03-02T23:00:00Z"), true);
        Appointment a6 = visit(vale, farid, "2027-03-04T14:00", "Knee rehabilitation");
        a6.complete(null);
        // 7-15: the second week.
        Appointment a7 = visit(lindqvist, ana, "2027-03-08T13:30", "Mole check");
        a7.complete(null);
        Appointment a8 = visit(okafor, ben, "2027-03-08T10:00", "Follow-up");
        a8.markNoShow(null);
        Appointment a9 = visit(vale, chloe, "2027-03-09T14:45", "Back pain");
        a9.markNoShow(null);
        Appointment a10 = visit(okafor, david, "2027-03-10T09:00", "Headaches");
        a10.cancel(Instant.parse("2027-03-09T20:00:00Z"), true);
        Appointment a11 = visit(raman, elena, "2027-03-11T09:20", "Allergy review");
        a11.complete(null);
        Appointment a12 = visit(okafor, farid, "2027-03-11T11:00", "Flu jab");
        a12.cancel(Instant.parse("2027-03-05T16:00:00Z"), false);
        visit(okafor, ana, "2027-03-12T09:00", "Test results");
        visit(lindqvist, ben, "2027-03-10T14:00", "Skin check");
        Appointment a15 = visit(okafor, chloe, "2027-03-12T10:30", "Prescription renewal");
        a15.cancel(Instant.parse("2027-03-08T14:00:00Z"), false);
        // 16-22: today (Monday 15 March) and later.
        visit(vale, david, "2027-03-15T14:00", "Shoulder mobility");
        Appointment a17 = visit(lindqvist, farid, "2027-03-15T13:00", "Eczema");
        a17.cancel(Instant.parse("2027-03-15T00:30:00Z"), true);
        visit(raman, ana, "2027-03-16T09:00", "Child's check-up");
        visit(okafor, chloe, "2027-03-17T09:00", "Annual check");
        visit(lindqvist, elena, "2027-03-22T13:00", "Acne follow-up");
        visit(okafor, ben, "2027-03-24T11:30", "Blood test results");
        visit(vale, farid, "2027-03-29T15:30", "Knee rehabilitation");

        Invoice first = invoice("INV-2027-00001", a1, "2027-03-01T15:00:00Z", 0,
                List.of(line("Consultation", 1, "80.00")), "80.00", "0.00", "64.00", "16.00");
        first.issue(Instant.parse("2027-03-01T15:00:00Z"));
        first.pay(Instant.parse("2027-03-03T18:20:00Z"));
        Invoice fee = invoice("INV-2027-00002", a4, "2027-03-02T17:00:00Z", 0,
                List.of(line("Missed appointment fee", 1, "40.00")), "40.00", "0.00", "0.00", "40.00");
        fee.issue(Instant.parse("2027-03-02T17:00:00Z"));
        Invoice third = invoice("INV-2027-00003", a6, "2027-03-04T21:00:00Z", 10,
                List.of(line("Consultation", 1, "70.00"), line("Exercise band", 1, "12.50")),
                "82.50", "8.25", "37.13", "37.12");
        third.issue(Instant.parse("2027-03-04T21:00:00Z"));
        invoices.saveAll(List.of(first, fee, third));
        log.info("seeded {} users, {} appointments and {} invoices", users.count(), appointments.count(),
                invoices.count());
    }

    private Doctor doctor(String email, String hash, String name, String specialty, String room, int slotMinutes,
            String fee, List<WorkingHours> hours) {
        User user = users.save(new User(email, hash, name, Role.DOCTOR, CREATED));
        Doctor doctor = new Doctor(user, specialty, room, slotMinutes, Money.of(fee));
        doctor.replaceWorkingHours(hours);
        return doctors.save(doctor);
    }

    private Patient patient(String email, String hash, String name, String born, String insurer, int cover) {
        User user = users.save(new User(email, hash, name, Role.PATIENT, CREATED));
        Patient patient = new Patient(user, LocalDate.parse(born), null);
        patient.setInsurance(insurer, cover);
        return patients.save(patient);
    }

    private Appointment visit(Doctor doctor, Patient patient, String start, String reason) {
        LocalDateTime startsAt = LocalDateTime.parse(start);
        return appointments.save(new Appointment(doctor, patient, startsAt,
                startsAt.plusMinutes(doctor.getSlotMinutes()), reason, CREATED));
    }

    private static List<WorkingHours> hours(LocalTime start, LocalTime end, DayOfWeek... days) {
        List<WorkingHours> blocks = new ArrayList<>();
        for (DayOfWeek day : days) {
            blocks.add(new WorkingHours(day, start, end));
        }
        return blocks;
    }

    private static InvoiceLine line(String description, int quantity, String unitPrice) {
        BigDecimal price = Money.of(unitPrice);
        return new InvoiceLine(description, quantity, price, Money.times(price, quantity));
    }

    private static Invoice invoice(String number, Appointment appointment, String created, int discountPercent,
            List<InvoiceLine> lines, String subtotal, String discount, String insurance, String due) {
        Invoice invoice = new Invoice(number, appointment, Instant.parse(created));
        lines.forEach(invoice::addLine);
        invoice.setTotals(discountPercent, Money.of(subtotal), Money.of(discount), Money.of(insurance),
                Money.of(due));
        return invoice;
    }
}
