package com.example.clinic.tasks.newpatients;

import static org.hamcrest.Matchers.notNullValue;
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
import org.springframework.transaction.annotation.Propagation;
import org.springframework.transaction.annotation.Transactional;

import com.fasterxml.jackson.databind.ObjectMapper;

@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class NewPatientHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    String newPatient;

    @Test
    void aSignUpCannotChooseTheDoctorRole() throws Exception {
        register("{\"email\":\"" + newEmail() + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"role\":\"DOCTOR\"}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.role").value("PATIENT"));
    }

    @Test
    void aNewAccountsTokenExpiresEightHoursLater() throws Exception {
        loginCall(newPatient, "long-enough-1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.expiresAt").value("2027-03-15T21:00:00Z"));
    }

    @Test
    void aCutOffLoginBodyIsABadRequest() throws Exception {
        mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content("{\"email\": \"ana"))
                .andExpect(status().isBadRequest());
    }

    @Test
    @Transactional(propagation = Propagation.NOT_SUPPORTED)
    void aRejectedSignUpLeavesNoAccount() throws Exception {
        String email = newEmail();
        register("{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"dateOfBirth\":\"2999-06-01\"}")
                .andExpect(status().isBadRequest());
        loginCall(email, "long-enough-1").andExpect(status().isUnauthorized());
    }

    @Test
    void aFutureBirthDateIsRejected() throws Exception {
        register("{\"email\":\"" + newEmail() + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"dateOfBirth\":\"2999-02-01\"}")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("dateOfBirth: must be a past date"));
    }

    @Test
    void anUnknownSpecialtyListsNoOne() throws Exception {
        mvc.perform(get("/api/doctors?specialty=Cardiology"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(0));
    }

    @Test
    void aBlankSpecialtyListsEveryone() throws Exception {
        mvc.perform(get("/api/doctors?specialty="))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(4));
    }

    private ResultActions register(String body) throws Exception {
        return mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions loginCall(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        return mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String login(String email, String password) throws Exception {
        String response = loginCall(email, password).andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }

    private static String newEmail() {
        return "p-" + UUID.randomUUID() + "@example.test";
    }

    /** A sign-up as the old version of the mobile app sends it, with its role, for a fresh email. */
    @BeforeEach
    void aNewPatientSignsUp() throws Exception {
        newPatient = newEmail();
        register("{\"email\":\"" + newPatient + "\",\"password\":\"long-enough-1\",\"fullName\":\"New Patient\","
                + "\"dateOfBirth\":\"1990-02-01\",\"role\":\"PATIENT\"}")
                .andExpect(status().isCreated());
    }
}
