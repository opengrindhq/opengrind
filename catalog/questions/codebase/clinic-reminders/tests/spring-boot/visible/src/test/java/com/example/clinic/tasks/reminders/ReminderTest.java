package com.example.clinic.tasks.reminders;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.UUID;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.http.MediaType;
import org.springframework.test.annotation.DirtiesContext;
import org.springframework.test.context.ActiveProfiles;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.test.web.servlet.ResultActions;
import org.springframework.transaction.annotation.Propagation;
import org.springframework.transaction.annotation.Transactional;

import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * The reminder job, run by the front desk over HTTP. The clinic's clock is fixed at Monday 15 March
 * 2027, 09:00 clinic time (see application-test.properties), and the job's timer is off in tests.
 * The visits it starts from are in the README's seed table; tests that count only their own
 * bookings first have Ana cancel her visit on Tuesday.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class ReminderTest {

    static final long OKAFOR = 1;
    static final long ANAS_TUESDAY_VISIT = 18;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void theDeskRunsTheReminders() throws Exception {
        runReminders(signIn("admin@clinic.test", "admin-pass-1"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.sent").value(2));
    }

    /** Runs outside the test's transaction; the context is rebuilt afterwards. */
    @Test
    @Transactional(propagation = Propagation.NOT_SUPPORTED)
    @DirtiesContext(methodMode = DirtiesContext.MethodMode.AFTER_METHOD)
    void aSecondRunSendsNothingNew() throws Exception {
        String desk = signIn("admin@clinic.test", "admin-pass-1");
        runReminders(desk).andExpect(status().isOk());
        runReminders(desk)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.sent").value(0));
    }

    @Test
    void aVisitLaterTodayIsReminded() throws Exception {
        cancelAnasTuesdayVisit();
        book(newPatient(), OKAFOR, "2027-03-15T11:00:00").andExpect(status().isCreated());
        runReminders(signIn("admin@clinic.test", "admin-pass-1")).andExpect(jsonPath("$.sent").value(2));
    }

    @Test
    void aPatientCannotRunTheReminders() throws Exception {
        runReminders(signIn("ana.silva@clinic.test", "patient-pass-1")).andExpect(status().isForbidden());
    }

    @Test
    void aCancelledVisitIsNotReminded() throws Exception {
        cancelAnasTuesdayVisit();
        String me = newPatient();
        String booked = book(me, OKAFOR, "2027-03-15T11:00:00")
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        long id = json.readTree(booked).get("id").asLong();
        mvc.perform(post("/api/appointments/" + id + "/cancel").header("Authorization", "Bearer " + me))
                .andExpect(status().isOk());
        runReminders(signIn("admin@clinic.test", "admin-pass-1")).andExpect(jsonPath("$.sent").value(1));
    }

    @Test
    void aVisitTwoDaysAheadIsNotRemindedYet() throws Exception {
        cancelAnasTuesdayVisit();
        book(newPatient(), OKAFOR, "2027-03-17T10:00:00").andExpect(status().isCreated());
        runReminders(signIn("admin@clinic.test", "admin-pass-1")).andExpect(jsonPath("$.sent").value(1));
    }

    private ResultActions runReminders(String token) throws Exception {
        return mvc.perform(post("/api/admin/reminders/run").header("Authorization", "Bearer " + token));
    }

    private void cancelAnasTuesdayVisit() throws Exception {
        String ana = signIn("ana.silva@clinic.test", "patient-pass-1");
        mvc.perform(post("/api/appointments/" + ANAS_TUESDAY_VISIT + "/cancel").header("Authorization", "Bearer " + ana))
                .andExpect(status().isOk());
    }

    private ResultActions book(String token, long doctorId, String startsAt) throws Exception {
        String body = "{\"doctorId\":" + doctorId + ",\"startsAt\":\"" + startsAt + "\",\"reason\":\"Check-up\"}";
        return mvc.perform(post("/api/appointments").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String signIn(String email, String password) throws Exception {
        String login = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(login))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }

    /** Signs up a new patient and returns their token. */
    private String newPatient() throws Exception {
        String email = "p-" + UUID.randomUUID() + "@example.test";
        String account = "{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Test Patient\"}";
        mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(account))
                .andExpect(status().isCreated());
        return signIn(email, "long-enough-1");
    }
}
