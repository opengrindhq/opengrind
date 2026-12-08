package com.example.clinic.tasks.monthend;

import static org.hamcrest.Matchers.notNullValue;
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

/**
 * Closing the month, over HTTP, against the seed data in the README. Before each test Dr Okafor
 * bills Ben Carter's completed visit of 1 March (appointment 2) and the desk issues the invoice.
 * The clock is fixed at Monday 15 March 2027, 09:00 clinic time.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class MonthEndTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    long bensInvoice;

    @Test
    void aDoctorCannotVoidAnInvoice() throws Exception {
        postAs(login("maya.okafor@clinic.test", "doctor-pass-1"), "/api/invoices/" + bensInvoice + "/void", null)
                .andExpect(status().isForbidden());
    }

    @Test
    void aPatientPaysTheirIssuedInvoice() throws Exception {
        postAs(login("ben.carter@clinic.test", "patient-pass-1"), "/api/invoices/" + bensInvoice + "/pay", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("PAID"))
                .andExpect(jsonPath("$.paidAt").value(notNullValue()));
    }

    @Test
    void theRevenueReportIncludesItsLastDay() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/revenue?from=2027-03-01&to=2027-03-04")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.invoices").value(3));
    }

    @Test
    void theRevenueReportSplitsInsurerAndPatient() throws Exception {
        getAs(login("admin@clinic.test", "admin-pass-1"), "/api/reports/revenue?from=2027-03-01&to=2027-03-31")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.insurance").value("101.13"))
                .andExpect(jsonPath("$.patientDue").value("173.12"));
    }

    @Test
    void theDeskVoidsAnIssuedInvoice() throws Exception {
        postAs(login("admin@clinic.test", "admin-pass-1"), "/api/invoices/" + bensInvoice + "/void", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("VOID"));
    }

    @Test
    void aVoidedInvoiceLeavesTheRevenueReport() throws Exception {
        String desk = login("admin@clinic.test", "admin-pass-1");
        postAs(desk, "/api/invoices/2/void", null).andExpect(status().isOk());
        getAs(desk, "/api/reports/revenue?from=2027-03-01&to=2027-03-31")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.invoices").value(3));
    }

    @Test
    void aPatientListsTheirInvoicesNewestFirst() throws Exception {
        postAs(login("tomas.lindqvist@clinic.test", "doctor-pass-1"), "/api/invoices",
                "{\"appointmentId\": 7, \"lines\": [{\"description\": \"Skin check\", \"quantity\": 1, \"unitPrice\": \"120.00\"}]}")
                .andExpect(status().isCreated());
        getAs(login("ana.silva@clinic.test", "patient-pass-1"), "/api/invoices/mine")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(2))
                .andExpect(jsonPath("$[0].appointmentId").value(7))
                .andExpect(jsonPath("$[0].status").value("DRAFT"))
                .andExpect(jsonPath("$[1].number").value("INV-2027-00001"));
    }

    @Test
    void aPatientWithNoInvoicesGetsAnEmptyList() throws Exception {
        getAs(login("elena.rossi@clinic.test", "patient-pass-1"), "/api/invoices/mine")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(0));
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
