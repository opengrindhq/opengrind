package com.example.clinic.tasks.privacy;

import static org.hamcrest.Matchers.nullValue;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.nio.charset.StandardCharsets;
import java.util.Base64;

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
 * Who may read what, over HTTP, against the seed data in the README. Ana Silva has patient id 1
 * (user 6), Ben Carter patient 2; Dr Okafor is doctor 1 and saw Ana and Ben on Monday 1 March.
 * A token is a URL-safe Base64 payload, userId:role:expiresAtEpochSecond, a dot and a signature.
 * The clock is fixed at Monday 15 March 2027, 09:00 clinic time.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class PrivacyTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aTokenWithAChangedRoleIsRefused() throws Exception {
        String forged = tampered(login("ana.silva@clinic.test", "patient-pass-1"), p -> p.replace(":PATIENT:", ":ADMIN:"));
        getAs(forged, "/api/reports/daily?date=2027-03-08").andExpect(status().isUnauthorized());
    }

    @Test
    void aPatientCannotReadAnotherPatientsRecord() throws Exception {
        getAs(login("ben.carter@clinic.test", "patient-pass-1"), "/api/patients/1")
                .andExpect(status().isForbidden());
    }

    @Test
    void aDoctorsDayListHoldsOnlyTheirVisits() throws Exception {
        getAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/doctors/1/appointments?date=2027-03-01")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(2))
                .andExpect(jsonPath("$[0].doctorId").value(1))
                .andExpect(jsonPath("$[1].doctorId").value(1));
    }

    @Test
    void aPatientReadsTheirOwnRecord() throws Exception {
        getAs(login("ana.silva@clinic.test", "patient-pass-1"), "/api/patients/1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.fullName").value("Ana Silva"));
    }

    @Test
    void aDoctorReadsAnyPatientsRecord() throws Exception {
        getAs(login("henrik.vale@clinic.test", "doctor-pass-1"), "/api/patients/2")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.fullName").value("Ben Carter"));
    }

    @Test
    void theDeskSetsAPatientsInsurance() throws Exception {
        putAs(login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                "{\"insurer\": \"Harbor Mutual\", \"coverPercent\": 50}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.id").value(2))
                .andExpect(jsonPath("$.insurer").value("Harbor Mutual"))
                .andExpect(jsonPath("$.insuranceCoverPercent").value(50));
    }

    @Test
    void clearingTheInsurerSetsTheCoverToZero() throws Exception {
        String desk = login("admin@clinic.test", "admin-pass-1");
        putAs(desk, "/api/admin/patients/1/insurance", "{\"insurer\": null, \"coverPercent\": 80}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.insuranceCoverPercent").value(0));
        getAs(desk, "/api/patients/1")
                .andExpect(jsonPath("$.insurer").value(nullValue()))
                .andExpect(jsonPath("$.insuranceCoverPercent").value(0));
    }

    /** The token with its payload changed by `change`, the signature kept as it was. */
    private static String tampered(String token, java.util.function.UnaryOperator<String> change) {
        int dot = token.indexOf(".");
        String payload = new String(Base64.getUrlDecoder().decode(token.substring(0, dot)), StandardCharsets.UTF_8);
        String changed = Base64.getUrlEncoder().withoutPadding()
                .encodeToString(change.apply(payload).getBytes(StandardCharsets.UTF_8));
        return changed + token.substring(dot);
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private ResultActions putAs(String token, String path, String body) throws Exception {
        return mvc.perform(put(path).header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
