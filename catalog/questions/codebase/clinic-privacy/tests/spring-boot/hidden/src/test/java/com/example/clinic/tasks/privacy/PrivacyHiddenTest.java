package com.example.clinic.tasks.privacy;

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

@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class PrivacyHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aChangedRoleCannotRunTheReminders() throws Exception {
        String forged = tampered(login("ana.silva@clinic.test", "patient-pass-1"), p -> p.replace(":PATIENT:", ":ADMIN:"));
        mvc.perform(post("/api/admin/reminders/run").header("Authorization", "Bearer " + forged))
                .andExpect(status().isUnauthorized());
    }

    @Test
    void aTokenForAnotherUserIsRefused() throws Exception {
        String forged = tampered(login("ana.silva@clinic.test", "patient-pass-1"), p -> "7" + p.substring(p.indexOf(":")));
        getAs(forged, "/api/me").andExpect(status().isUnauthorized());
    }

    @Test
    void aPatientCannotReadAnotherPatientsAttendance() throws Exception {
        getAs(login("ben.carter@clinic.test", "patient-pass-1"), "/api/patients/1/attendance")
                .andExpect(status().isForbidden());
    }

    @Test
    void theDeskSeesEachDoctorsOwnDay() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/doctors/2/appointments?date=2027-03-01")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(1))
                .andExpect(jsonPath("$[0].id").value(3));
    }

    @Test
    void anotherDoctorCannotReadTheDayList() throws Exception {
        getAs(login("tomas.lindqvist@clinic.test", "doctor-pass-1"), "/api/doctors/1/appointments?date=2027-03-01")
                .andExpect(status().isForbidden());
    }

    @Test
    void freeSlotsStillLeaveOutBookedOnes() throws Exception {
        mvc.perform(get("/api/doctors/1/slots?date=2027-03-17"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.slots[0].startsAt").value("2027-03-17T09:30:00"));
    }

    @Test
    void aCoverOverAHundredIsRejected() throws Exception {
        putAs(login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                "{\"insurer\": \"Harbor Mutual\", \"coverPercent\": 120}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void oldInvoicesKeepTheirAmounts() throws Exception {
        String desk = login("admin@clinic.test", "admin-pass-1");
        putAs(desk, "/api/admin/patients/1/insurance", "{\"insurer\": \"Harbor Mutual\", \"coverPercent\": 10}")
                .andExpect(status().isOk());
        getAs(desk, "/api/invoices/1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.insuranceShare").value("64.00"));
    }

    @Test
    void aNewInvoiceUsesTheNewCover() throws Exception {
        putAs(login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/2/insurance",
                "{\"insurer\": \"Harbor Mutual\", \"coverPercent\": 50}")
                .andExpect(status().isOk());
        mvc.perform(post("/api/invoices").header("Authorization", "Bearer " + login("maya.okafor@clinic.test", "doctor-pass-1"))
                        .contentType(MediaType.APPLICATION_JSON)
                        .content("{\"appointmentId\": 2, \"lines\": [{\"description\": \"Consultation\", \"quantity\": 1, \"unitPrice\": \"80.00\"}]}"))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.insuranceShare").value("40.00"))
                .andExpect(jsonPath("$.patientDue").value("40.00"));
    }

    @Test
    void insuranceForAnUnknownPatientIsNotFound() throws Exception {
        putAs(login("admin@clinic.test", "admin-pass-1"), "/api/admin/patients/99/insurance",
                "{\"insurer\": \"Harbor Mutual\", \"coverPercent\": 50}")
                .andExpect(status().isNotFound());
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
