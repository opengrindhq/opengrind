package com.example.clinic.tasks.hours;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.UUID;

import org.hamcrest.Matchers;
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
 * More checks on doctors' hours and free slots. The clinic's clock is fixed at Monday 15 March 2027,
 * 09:00 clinic time.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class DoctorHoursHiddenTest {

    static final long OKAFOR = 1;
    static final long VALE = 4;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void blocksOnSeveralDaysInAnyOrderAreAccepted() throws Exception {
        String okafor = signIn("maya.okafor@clinic.test", "doctor-pass-1");
        setHours(okafor, OKAFOR, block("TUESDAY", "09:00", "12:00"), block("MONDAY", "14:00", "17:00"),
                block("MONDAY", "09:00", "12:00"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.workingHours.length()").value(3))
                .andExpect(jsonPath("$.workingHours[0].dayOfWeek").value("MONDAY"))
                .andExpect(jsonPath("$.workingHours[0].start").value("09:00"))
                .andExpect(jsonPath("$.workingHours[1].dayOfWeek").value("MONDAY"))
                .andExpect(jsonPath("$.workingHours[1].start").value("14:00"))
                .andExpect(jsonPath("$.workingHours[2].dayOfWeek").value("TUESDAY"))
                .andExpect(jsonPath("$.workingHours[2].start").value("09:00"));
    }

    @Test
    void theLastSlotCanBeBooked() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T11:30:00")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.endsAt").value("2027-03-16T12:00:00"));
    }

    @Test
    void drValeListsThursdayInHisHours() throws Exception {
        mvc.perform(get("/api/doctors/" + VALE))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.workingHours[?(@.dayOfWeek == 'THURSDAY')].start").value(Matchers.contains("14:00")))
                .andExpect(jsonPath("$.workingHours[?(@.dayOfWeek == 'THURSDAY')].end").value(Matchers.contains("17:00")));
    }

    @Test
    void newHoursChangeTheFreeSlots() throws Exception {
        String okafor = signIn("maya.okafor@clinic.test", "doctor-pass-1");
        setHours(okafor, OKAFOR, block("TUESDAY", "09:00", "10:15")).andExpect(status().isOk());
        mvc.perform(get("/api/doctors/" + OKAFOR + "/slots?date=2027-03-16"))
                .andExpect(jsonPath("$.slots[*].startsAt").value(Matchers.contains("2027-03-16T09:00:00", "2027-03-16T09:30:00")));
    }

    @Test
    void aBookedSlotIsNotOffered() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
        mvc.perform(get("/api/doctors/" + OKAFOR + "/slots?date=2027-03-16"))
                .andExpect(jsonPath("$.slots[*].startsAt").value(Matchers.not(Matchers.hasItem("2027-03-16T10:00:00"))))
                .andExpect(jsonPath("$.slots[*].startsAt").value(Matchers.hasItems("2027-03-16T09:30:00", "2027-03-16T10:30:00")));
    }

    @Test
    void aPatientCannotChangeTheHours() throws Exception {
        String ana = signIn("ana.silva@clinic.test", "patient-pass-1");
        setHours(ana, OKAFOR, block("MONDAY", "09:00", "12:00")).andExpect(status().isForbidden());
    }

    private static String block(String day, String start, String end) {
        return "{\"dayOfWeek\":\"" + day + "\",\"start\":\"" + start + "\",\"end\":\"" + end + "\"}";
    }

    private ResultActions setHours(String token, long doctorId, String... blocks) throws Exception {
        String body = "{\"blocks\":[" + String.join(",", blocks) + "]}";
        return mvc.perform(put("/api/doctors/" + doctorId + "/hours").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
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
