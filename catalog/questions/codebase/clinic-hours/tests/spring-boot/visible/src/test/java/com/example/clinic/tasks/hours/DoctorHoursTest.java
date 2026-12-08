package com.example.clinic.tasks.hours;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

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
 * Doctors' weekly hours and the free slots worked out from them, over HTTP. The clinic's clock is
 * fixed at Monday 15 March 2027, 09:00 clinic time (see application-test.properties).
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class DoctorHoursTest {

    static final long OKAFOR = 1;
    static final long VALE = 4;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void blocksGivenOutOfOrderAreAccepted() throws Exception {
        String okafor = signIn("maya.okafor@clinic.test", "doctor-pass-1");
        setHours(okafor, OKAFOR, block("MONDAY", "13:00", "15:00"), block("MONDAY", "09:00", "12:00"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.workingHours.length()").value(2))
                .andExpect(jsonPath("$.workingHours[0].start").value("09:00"))
                .andExpect(jsonPath("$.workingHours[0].end").value("12:00"))
                .andExpect(jsonPath("$.workingHours[1].start").value("13:00"))
                .andExpect(jsonPath("$.workingHours[1].end").value("15:00"));
    }

    @Test
    void theLastSlotOfTheMorningIsOffered() throws Exception {
        mvc.perform(get("/api/doctors/" + OKAFOR + "/slots?date=2027-03-16"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.slots.length()").value(6))
                .andExpect(jsonPath("$.slots[5].startsAt").value("2027-03-16T11:30:00"))
                .andExpect(jsonPath("$.slots[5].endsAt").value("2027-03-16T12:00:00"));
    }

    @Test
    void drValeHasThursdaySlots() throws Exception {
        mvc.perform(get("/api/doctors/" + VALE + "/slots?date=2027-03-18"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.slots.length()").value(Matchers.greaterThan(0)))
                .andExpect(jsonPath("$.slots[0].startsAt").value("2027-03-18T14:00:00"));
    }

    @Test
    void overlappingBlocksAreRejected() throws Exception {
        String okafor = signIn("maya.okafor@clinic.test", "doctor-pass-1");
        setHours(okafor, OKAFOR, block("MONDAY", "09:00", "12:00"), block("MONDAY", "11:00", "13:00"))
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value(Matchers.containsString("overlap")));
    }

    @Test
    void anotherDoctorCannotChangeTheHours() throws Exception {
        String lindqvist = signIn("tomas.lindqvist@clinic.test", "doctor-pass-1");
        setHours(lindqvist, OKAFOR, block("MONDAY", "09:00", "12:00")).andExpect(status().isForbidden());
    }

    @Test
    void aBlockThatEndsBeforeItStartsIsRejected() throws Exception {
        String okafor = signIn("maya.okafor@clinic.test", "doctor-pass-1");
        setHours(okafor, OKAFOR, block("FRIDAY", "12:00", "09:00")).andExpect(status().isBadRequest());
    }

    private static String block(String day, String start, String end) {
        return "{\"dayOfWeek\":\"" + day + "\",\"start\":\"" + start + "\",\"end\":\"" + end + "\"}";
    }

    private ResultActions setHours(String token, long doctorId, String... blocks) throws Exception {
        String body = "{\"blocks\":[" + String.join(",", blocks) + "]}";
        return mvc.perform(put("/api/doctors/" + doctorId + "/hours").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String signIn(String email, String password) throws Exception {
        String login = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(login))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
