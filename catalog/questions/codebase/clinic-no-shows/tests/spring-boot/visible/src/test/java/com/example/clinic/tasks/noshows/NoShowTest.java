package com.example.clinic.tasks.noshows;

import static org.hamcrest.Matchers.notNullValue;
import static org.hamcrest.Matchers.nullValue;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.UUID;

import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.http.MediaType;
import org.springframework.test.context.ActiveProfiles;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.transaction.annotation.Transactional;

import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * Missed visits, over HTTP, against the seed data in the README. Appointment 13 is Ana Silva's
 * visit with Dr Okafor on Friday 12 March, still booked: nobody has closed it. 15 was cancelled.
 * The clock is fixed at Monday 15 March 2027, 09:00 clinic time.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class NoShowTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    String newPatient;
    long newBooking;

    @Test
    void aPatientCannotMarkTheirOwnVisitAsMissed() throws Exception {
        noShow(login("ana.silva@clinic.test", "patient-pass-1"), 13, null)
                .andExpect(status().isForbidden());
    }

    @Test
    void theDoctorMarksANoShowAndChargesTheFee() throws Exception {
        String response = noShow(login("maya.okafor@clinic.test", "doctor-pass-1"), 13,
                "{\"note\": \"No answer on two calls\", \"chargeFee\": true}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("NO_SHOW"))
                .andExpect(jsonPath("$.note").value("No answer on two calls"))
                .andExpect(jsonPath("$.invoiceId").value(notNullValue()))
                .andReturn().getResponse().getContentAsString();
        long invoiceId = json.readTree(response).get("invoiceId").asLong();
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/invoices/" + invoiceId)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("ISSUED"))
                .andExpect(jsonPath("$.lines[0].description").value("Missed appointment fee"))
                .andExpect(jsonPath("$.insuranceShare").value("0.00"))
                .andExpect(jsonPath("$.patientDue").value("40.00"));
    }

    @Test
    void aCancelledVisitCannotBeMarkedAsMissed() throws Exception {
        noShow(login("maya.okafor@clinic.test", "doctor-pass-1"), 15, null)
                .andExpect(status().isConflict());
    }

    @Test
    void theMissedReportCountsOnlyTheChosenWeek() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/missed?from=2027-03-08&to=2027-03-14")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.doctors.length()").value(2))
                .andExpect(jsonPath("$.doctors[0].doctorId").value(1))
                .andExpect(jsonPath("$.doctors[0].noShows").value(1))
                .andExpect(jsonPath("$.doctors[0].lateCancellations").value(1))
                .andExpect(jsonPath("$.doctors[0].missed").value(2))
                .andExpect(jsonPath("$.doctors[1].doctorId").value(4))
                .andExpect(jsonPath("$.doctors[1].missed").value(1));
    }

    @Test
    void patientsCanStillCancelTheirOwnVisits() throws Exception {
        mvc.perform(post("/api/appointments/" + newBooking + "/cancel").header("Authorization", "Bearer " + newPatient))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("CANCELLED"))
                .andExpect(jsonPath("$.lateCancellation").value(false));
    }

    @Test
    void theDeskMarksANoShowWithoutABody() throws Exception {
        noShow(login("admin@clinic.test", "admin-pass-1"), 14, null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("NO_SHOW"))
                .andExpect(jsonPath("$.note").value(nullValue()))
                .andExpect(jsonPath("$.invoiceId").value(nullValue()));
    }

    @Test
    void aPatientSeesTheirOwnAttendance() throws Exception {
        getAs(login("ana.silva@clinic.test", "patient-pass-1"), "/api/patients/1/attendance")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.patientId").value(1))
                .andExpect(jsonPath("$.completed").value(2))
                .andExpect(jsonPath("$.noShows").value(0))
                .andExpect(jsonPath("$.lateCancellations").value(0))
                .andExpect(jsonPath("$.upcoming").value(1));
    }

    @Test
    void aNewPatientsAttendanceShowsTheirBooking() throws Exception {
        String me = getAs(newPatient, "/api/me").andReturn().getResponse().getContentAsString();
        long patientId = json.readTree(me).get("patientId").asLong();
        getAs(newPatient, "/api/patients/" + patientId + "/attendance")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.completed").value(0))
                .andExpect(jsonPath("$.upcoming").value(1));
    }

    @Test
    void aPatientCannotSeeAnotherPatientsAttendance() throws Exception {
        getAs(newPatient, "/api/patients/1/attendance")
                .andExpect(status().isForbidden());
    }

    private ResultActions noShow(String token, long appointmentId, String body) throws Exception {
        var request = post("/api/appointments/" + appointmentId + "/no-show").header("Authorization", "Bearer " + token);
        if (body != null) {
            request.contentType(MediaType.APPLICATION_JSON).content(body);
        }
        return mvc.perform(request);
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }

    /** A new patient, signed in, with a visit booked with Dr Okafor tomorrow at 10:00. */
    @BeforeEach
    void newPatientWithABooking() throws Exception {
        String email = "p-" + UUID.randomUUID() + "@example.test";
        String account = "{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"New Patient\"}";
        mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(account))
                .andExpect(status().isCreated());
        newPatient = login(email, "long-enough-1");
        String booked = mvc.perform(post("/api/appointments").header("Authorization", "Bearer " + newPatient)
                        .contentType(MediaType.APPLICATION_JSON)
                        .content("{\"doctorId\": 1, \"startsAt\": \"2027-03-16T10:00:00\"}"))
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        newBooking = json.readTree(booked).get("id").asLong();
    }
}

