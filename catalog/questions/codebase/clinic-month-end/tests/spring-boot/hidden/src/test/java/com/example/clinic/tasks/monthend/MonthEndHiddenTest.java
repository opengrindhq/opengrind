package com.example.clinic.tasks.monthend;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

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
class MonthEndHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    long bensInvoice;

    @Test
    void aPatientCannotVoidTheirOwnInvoice() throws Exception {
        postAs(login("ben.carter@clinic.test", "patient-pass-1"), "/api/invoices/" + bensInvoice + "/void", null)
                .andExpect(status().isForbidden());
    }

    @Test
    void aDraftCannotBePaid() throws Exception {
        String billed = postAs(login("tomas.lindqvist@clinic.test", "doctor-pass-1"), "/api/invoices",
                        "{\"appointmentId\": 7, \"lines\": [{\"description\": \"Skin check\", \"quantity\": 1, \"unitPrice\": \"120.00\"}]}")
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        long draft = json.readTree(billed).get("id").asLong();
        postAs(login("ana.silva@clinic.test", "patient-pass-1"), "/api/invoices/" + draft + "/pay", null)
                .andExpect(status().isConflict());
    }

    @Test
    void anotherPatientCannotPayTheInvoice() throws Exception {
        postAs(login("ana.silva@clinic.test", "patient-pass-1"), "/api/invoices/" + bensInvoice + "/pay", null)
                .andExpect(status().isForbidden());
    }

    @Test
    void aOneDayRevenueReport() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/revenue?from=2027-03-02&to=2027-03-02")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.invoices").value(1));
    }

    @Test
    void todaysRevenueAddsTheNewInvoice() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/revenue?from=2027-03-15&to=2027-03-16")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.patientDue").value("80.00"));
    }

    @Test
    void payingTwiceIsAConflict() throws Exception {
        String ben = login("ben.carter@clinic.test", "patient-pass-1");
        postAs(ben, "/api/invoices/" + bensInvoice + "/pay", null).andExpect(status().isOk());
        postAs(ben, "/api/invoices/" + bensInvoice + "/pay", null).andExpect(status().isConflict());
    }

    @Test
    void aDoctorCannotListPatientInvoices() throws Exception {
        getAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices/mine")
                .andExpect(status().isForbidden());
    }

    @Test
    void theListHoldsOnlyThePatientsOwnInvoices() throws Exception {
        getAs(login("david.mensah@clinic.test", "patient-pass-1"), "/api/invoices/mine")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(1))
                .andExpect(jsonPath("$[0].id").value(2))
                .andExpect(jsonPath("$[0].patientId").value(4));
    }

    @Test
    void theInvoiceListNeedsAToken() throws Exception {
        mvc.perform(get("/api/invoices/mine")).andExpect(status().isUnauthorized());
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        var request = post(path).header("Authorization", "Bearer " + token);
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

    /** Dr Okafor bills appointment 2 (Ben Carter, no insurance) for a consultation; the desk issues it. */
    @BeforeEach
    void bensVisitIsBilledAndIssued() throws Exception {
        String billed = postAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices",
                        "{\"appointmentId\": 2, \"lines\": [{\"description\": \"Consultation\", \"quantity\": 1, \"unitPrice\": \"80.00\"}]}")
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        bensInvoice = json.readTree(billed).get("id").asLong();
        postAs(login("admin@clinic.test", "admin-pass-1"), "/api/invoices/" + bensInvoice + "/issue", null)
                .andExpect(status().isOk());
    }
}
