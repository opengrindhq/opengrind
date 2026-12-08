package com.example.clinic.tasks.invoices;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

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
class InvoiceTotalsHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void theInsuranceShareIsRoundedHalfUp() throws Exception {
        invoice(admin(), """
                {"appointmentId": 3, "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "27.33"}]}
                """)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.insuranceShare").value("13.67"))
                .andExpect(jsonPath("$.patientDue").value("13.66"));
    }

    @Test
    void aBigDiscountComesOffBeforeTheInsurersShare() throws Exception {
        invoice(admin(), """
                {"appointmentId": 11, "discountPercent": 20, "lines": [
                  {"description": "Allergy panel", "quantity": 1, "unitPrice": "90.00"},
                  {"description": "Test strip", "quantity": 3, "unitPrice": "4.15"}]}
                """)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.subtotal").value("102.45"))
                .andExpect(jsonPath("$.discount").value("20.49"))
                .andExpect(jsonPath("$.insuranceShare").value("65.57"))
                .andExpect(jsonPath("$.patientDue").value("16.39"));
    }

    @Test
    void aSavedInvoiceReadsBackTheSame() throws Exception {
        String token = admin();
        String created = invoice(token, """
                {"appointmentId": 2, "discountPercent": 15,
                 "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "45.50"}]}
                """)
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        long id = json.readTree(created).get("id").asLong();
        mvc.perform(get("/api/invoices/" + id).header("Authorization", "Bearer " + token))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.lines[0].amount").value("45.50"))
                .andExpect(jsonPath("$.discount").value("6.83"))
                .andExpect(jsonPath("$.patientDue").value("38.67"));
    }

    @Test
    void aNegativePriceIsRejected() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "lines": [
                  {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"},
                  {"description": "Refund", "quantity": 1, "unitPrice": "-20.00"}]}
                """)
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("lines[1].unitPrice: must be greater than or equal to 0.00"));
    }

    @Test
    void aLineWithoutADescriptionIsRejected() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "lines": [{"description": " ", "quantity": 1, "unitPrice": "80.00"}]}
                """)
                .andExpect(status().isBadRequest());
    }

    @Test
    void aDiscountOverFiftyIsRejected() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "discountPercent": 60,
                 "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]}
                """)
                .andExpect(status().isBadRequest());
    }

    @Test
    void anInvoiceNeedsALine() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "lines": []}
                """)
                .andExpect(status().isBadRequest());
    }

    @Test
    void anotherPatientCannotReadTheInvoice() throws Exception {
        mvc.perform(get("/api/invoices/3").header("Authorization", "Bearer "
                        + login("ana.silva@clinic.test", "patient-pass-1")))
                .andExpect(status().isForbidden());
        mvc.perform(get("/api/invoices/3").header("Authorization", "Bearer "
                        + login("farid.haddad@clinic.test", "patient-pass-1")))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.insuranceShare").value("37.13"));
    }

    private ResultActions invoice(String token, String body) throws Exception {
        return mvc.perform(post("/api/invoices").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }

    private String admin() throws Exception {
        return login("admin@clinic.test", "admin-pass-1");
    }
}

