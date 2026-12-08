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

/**
 * Signing up and finding a doctor, over HTTP, against the seed data in the README. Before each
 * test a new patient signs up the way the old version of the mobile app does, with
 * "role": "PATIENT" in the body. The clock is fixed at Monday 15 March 2027, 09:00 clinic time
 * (13:00 UTC), and a token lasts eight hours. Two tests run without a test transaction and sign
 * up with fresh emails, so what they save stays saved.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class NewPatientTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    String newPatient;

    @Test
    void signingUpAsAnAdminMakesAPatient() throws Exception {
        register("{\"email\":\"" + newEmail() + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"role\":\"ADMIN\"}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.role").value("PATIENT"))
                .andExpect(jsonPath("$.patientId").value(notNullValue()));
    }

    @Test
    void loginSaysWhenTheTokenExpires() throws Exception {
        loginCall("ana.silva@clinic.test", "patient-pass-1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.expiresAt").value("2027-03-15T21:00:00Z"));
    }

    @Test
    void aSignUpThatIsNotJsonIsABadRequest() throws Exception {
        register("{\"email\": ")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").isString())
                .andExpect(jsonPath("$.error").isNotEmpty());
    }

    @Test
    @Transactional(propagation = Propagation.NOT_SUPPORTED)
    void aRejectedSignUpCanBeTriedAgain() throws Exception {
        String email = newEmail();
        register("{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"dateOfBirth\":\"2999-02-01\"}")
                .andExpect(status().isBadRequest());
        register("{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Sam Lee\","
                + "\"dateOfBirth\":\"1990-02-01\"}")
                .andExpect(status().isCreated());
    }

    @Test
    void aNewPatientSignsIn() throws Exception {
        mvc.perform(get("/api/me").header("Authorization", "Bearer " + login(newPatient, "long-enough-1")))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.role").value("PATIENT"))
                .andExpect(jsonPath("$.patientId").value(notNullValue()));
    }

    @Test
    void aTakenEmailIsAConflict() throws Exception {
        register("{\"email\":\"ana.silva@clinic.test\",\"password\":\"long-enough-1\",\"fullName\":\"Ana Again\"}")
                .andExpect(status().isConflict());
    }

    @Test
    void doctorsOfOneSpecialty() throws Exception {
        mvc.perform(get("/api/doctors?specialty=Dermatology"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(1))
                .andExpect(jsonPath("$[0].fullName").value("Dr Tomas Lindqvist"));
    }

    @Test
    void theSpecialtyFilterIgnoresCase() throws Exception {
        mvc.perform(get("/api/doctors?specialty=dermatology"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(1))
                .andExpect(jsonPath("$[0].id").value(2));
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
