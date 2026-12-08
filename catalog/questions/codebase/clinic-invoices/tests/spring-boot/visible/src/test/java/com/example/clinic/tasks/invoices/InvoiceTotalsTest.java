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

/**
 * Billing a visit, over HTTP, against the seed data in the README. Appointment 2 is Ben Carter's
 * (no insurance) with Dr Okafor; 3 is Chloe Nguyen's (50% cover); 7 is Ana Silva's (80% cover).
 * All three are completed and not yet billed.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class InvoiceTotalsTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aVisitWithoutDiscountOrInsurance() throws Exception {
        String okafor = login("maya.okafor@clinic.test", "doctor-pass-1");
        invoice(okafor, """
                {"appointmentId": 2, "lines": [
                  {"description": "Consultation", "quantity": 1, "unitPrice": "80.00"},
                  {"description": "Blood test kit", "quantity": 2, "unitPrice": "12.50"}]}
                """)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.status").value("DRAFT"))
                .andExpect(jsonPath("$.lines[1].amount").value("25.00"))
                .andExpect(jsonPath("$.subtotal").value("105.00"))
                .andExpect(jsonPath("$.discount").value("0.00"))
                .andExpect(jsonPath("$.insuranceShare").value("0.00"))
                .andExpect(jsonPath("$.patientDue").value("105.00"));
    }

    @Test
    void theDiscountIsRoundedToTheNearestCent() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "discountPercent": 15,
                 "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "45.50"}]}
                """)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.subtotal").value("45.50"))
                .andExpect(jsonPath("$.discount").value("6.83"))
                .andExpect(jsonPath("$.patientDue").value("38.67"));
    }

    @Test
    void theInsurerPaysItsShareOfWhatIsLeftAfterTheDiscount() throws Exception {
        invoice(admin(), """
                {"appointmentId": 7, "discountPercent": 10,
                 "lines": [{"description": "Mole removal", "quantity": 1, "unitPrice": "200.00"}]}
                """)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.discount").value("20.00"))
                .andExpect(jsonPath("$.insuranceShare").value("144.00"))
                .andExpect(jsonPath("$.patientDue").value("36.00"));
    }

    @Test
    void aLineWithNoQuantityIsRejected() throws Exception {
        invoice(admin(), """
                {"appointmentId": 2, "lines": [{"description": "Consultation", "quantity": 0, "unitPrice": "80.00"}]}
                """)
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("lines[0].quantity: must be greater than or equal to 1"));
    }

    @Test
    void aVisitThatHasNotHappenedCannotBeBilled() throws Exception {
        invoice(admin(), """
                {"appointmentId": 19, "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]}
                """)
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.error").value("only a completed appointment can be invoiced"));
    }

    @Test
    void aVisitIsBilledOnce() throws Exception {
        invoice(admin(), """
                {"appointmentId": 1, "lines": [{"description": "Consultation", "quantity": 1, "unitPrice": "80.00"}]}
                """)
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.error").value("this appointment already has an invoice"));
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

