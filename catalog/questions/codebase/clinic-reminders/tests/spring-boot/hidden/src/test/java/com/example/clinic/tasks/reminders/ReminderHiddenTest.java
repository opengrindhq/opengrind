package com.example.clinic.tasks.reminders;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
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
 * More checks on the reminder job. The clinic's clock is fixed at Monday 15 March 2027, 09:00
 * clinic time.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class ReminderHiddenTest {

    static final long OKAFOR = 1;
    static final long ANAS_TUESDAY_VISIT = 18;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    /** Runs outside the test's transaction; the context is rebuilt afterwards. */
    @Test
    @Transactional(propagation = Propagation.NOT_SUPPORTED)
    @DirtiesContext(methodMode = DirtiesContext.MethodMode.AFTER_METHOD)
    void aMovedVisitIsRemindedAgain() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-15T11:00:00").andExpect(status().isCreated());
        String desk = signIn("admin@clinic.test", "admin-pass-1");
        runReminders(desk).andExpect(status().isOk());
        String david = signIn("david.mensah@clinic.test", "patient-pass-1");
        mvc.perform(post("/api/appointments/16/reschedule").header("Authorization", "Bearer " + david)
                .contentType(MediaType.APPLICATION_JSON).content("{\"startsAt\":\"2027-03-15T15:30:00\"}"))
                .andExpect(status().isOk());
        runReminders(desk).andExpect(jsonPath("$.sent").value(1));
    }

    @Test
    void aVisitExactlyADayAheadIsReminded() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T09:00:00").andExpect(status().isCreated());
        runReminders(signIn("admin@clinic.test", "admin-pass-1")).andExpect(jsonPath("$.sent").value(3));
    }

    @Test
    void aVisitJustOverADayAheadWaits() throws Exception {
        cancelAnasTuesdayVisit();
        book(newPatient(), OKAFOR, "2027-03-16T09:30:00").andExpect(status().isCreated());
        runReminders(signIn("admin@clinic.test", "admin-pass-1")).andExpect(jsonPath("$.sent").value(1));
    }

    @Test
    void aDoctorCannotRunTheReminders() throws Exception {
        runReminders(signIn("maya.okafor@clinic.test", "doctor-pass-1")).andExpect(status().isForbidden());
    }

    @Test
    void aDoctorCannotChangeAPatientsInsurance() throws Exception {
        setInsurance(signIn("maya.okafor@clinic.test", "doctor-pass-1"), 2).andExpect(status().isForbidden());
    }

    @Test
    void theDeskStillSetsInsurance() throws Exception {
        setInsurance(signIn("admin@clinic.test", "admin-pass-1"), 2)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.insurer").value("Harbor Mutual"));
    }

    private ResultActions runReminders(String token) throws Exception {
        return mvc.perform(post("/api/admin/reminders/run").header("Authorization", "Bearer " + token));
    }

    private ResultActions setInsurance(String token, long patientId) throws Exception {
        return mvc.perform(put("/api/admin/patients/" + patientId + "/insurance").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content("{\"insurer\":\"Harbor Mutual\",\"coverPercent\":50}"));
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
