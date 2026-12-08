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

@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class NoShowHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    String newPatient;
    long newBooking;

    @Test
    void aPatientCannotMarkSomeoneElsesVisitAsMissed() throws Exception {
        noShow(login("ana.silva@clinic.test", "patient-pass-1"), 14, null)
                .andExpect(status().isForbidden());
    }

    @Test
    void theNoteIsKeptWhenNoFeeIsCharged() throws Exception {
        noShow(login("maya.okafor@clinic.test", "doctor-pass-1"), 13,
                "{\"note\": \"Left a voicemail\", \"chargeFee\": false}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.note").value("Left a voicemail"))
                .andExpect(jsonPath("$.invoiceId").value(nullValue()));
    }

    @Test
    void aVisitIsMarkedMissedOnlyOnce() throws Exception {
        String okafor = login("maya.okafor@clinic.test", "doctor-pass-1");
        noShow(okafor, 13, null).andExpect(status().isOk());
        noShow(okafor, 13, null).andExpect(status().isConflict());
    }

    @Test
    void aCompletedVisitCannotBeMarkedAsMissed() throws Exception {
        noShow(login("maya.okafor@clinic.test", "doctor-pass-1"), 2, null)
                .andExpect(status().isConflict());
    }

    @Test
    void aVisitThatHasNotStartedCannotBeMarked() throws Exception {
        noShow(login("maya.okafor@clinic.test", "doctor-pass-1"), newBooking, null)
                .andExpect(status().isConflict());
    }

    @Test
    void anotherDoctorCannotMarkTheVisit() throws Exception {
        noShow(login("tomas.lindqvist@clinic.test", "doctor-pass-1"), 13, null)
                .andExpect(status().isForbidden());
    }

    @Test
    void theMissedReportForOneDay() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/missed?from=2027-03-09&to=2027-03-09")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.doctors.length()").value(1))
                .andExpect(jsonPath("$.doctors[0].doctorId").value(4))
                .andExpect(jsonPath("$.doctors[0].noShows").value(1))
                .andExpect(jsonPath("$.doctors[0].lateCancellations").value(0));
    }

    @Test
    void doctorsCannotReadTheMissedReport() throws Exception {
        getAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/reports/missed?from=2027-03-08&to=2027-03-14")
                .andExpect(status().isForbidden());
    }

    @Test
    void aDoctorSeesAPatientsAttendance() throws Exception {
        getAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/patients/4/attendance")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.completed").value(0))
                .andExpect(jsonPath("$.noShows").value(1))
                .andExpect(jsonPath("$.lateCancellations").value(1))
                .andExpect(jsonPath("$.upcoming").value(1));
    }

    @Test
    void theDeskSeesAttendanceWithOnlyLateCancellationsCounted() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/patients/6/attendance")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.completed").value(1))
                .andExpect(jsonPath("$.noShows").value(0))
                .andExpect(jsonPath("$.lateCancellations").value(1))
                .andExpect(jsonPath("$.upcoming").value(1));
    }

    @Test
    void theAttendanceOfAnUnknownPatientIsNotFound() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/patients/999/attendance")
                .andExpect(status().isNotFound())
                .andExpect(jsonPath("$.error").value("patient 999 not found"));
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

