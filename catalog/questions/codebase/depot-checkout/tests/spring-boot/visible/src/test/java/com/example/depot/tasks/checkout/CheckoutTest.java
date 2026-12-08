package com.example.depot.tasks.checkout;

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
 * Placing orders over HTTP, against the seed data in the README. The clock is fixed at Monday
 * 15 March 2027, 09:00 UTC. Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 8 tent.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class CheckoutTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aCheckoutHoldsTheStockForThirtyMinutes() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 1, \"quantity\": 2}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.status").value("RESERVED"))
                .andExpect(jsonPath("$.reservedUntil").value("2027-03-15T09:30:00Z"))
                .andExpect(jsonPath("$.subtotalCents").value(2400))
                .andExpect(jsonPath("$.shippingCents").value(495))
                .andExpect(jsonPath("$.totalCents").value(2895));
        stock(1).andExpect(jsonPath("$[0].locationCode").value("A-01"))
                .andExpect(jsonPath("$[0].reserved").value(6));
    }

    @Test
    void stockHeldForAnotherOrderIsNotSoldAgain() throws Exception {
        checkout(login("marco.diaz@mail.test"), "{\"productId\": 4, \"quantity\": 2}")
                .andExpect(status().isConflict());
    }

    @Test
    void anOrderBiggerThanOneShelfTakesFromTheNext() throws Exception {
        checkout(login("marco.diaz@mail.test"), "{\"productId\": 3, \"quantity\": 7}")
                .andExpect(status().isCreated());
        stock(3).andExpect(jsonPath("$[0].locationCode").value("B-02"))
                .andExpect(jsonPath("$[0].reserved").value(4))
                .andExpect(jsonPath("$[1].locationCode").value("C-01"))
                .andExpect(jsonPath("$[1].reserved").value(3));
    }

    @Test
    void aLineWithNoQuantityIsRejected() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 1, \"quantity\": 0}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void anOrderForMoreThanIsLeftIsRefused() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 8, \"quantity\": 3}")
                .andExpect(status().isConflict());
    }

    @Test
    void shippingIsFreeFromFifty() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 5, \"quantity\": 4}, {\"productId\": 1, \"quantity\": 2}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.subtotalCents").value(5000))
                .andExpect(jsonPath("$.shippingCents").value(0))
                .andExpect(jsonPath("$.totalCents").value(5000));
    }

    /** Places an order with these lines (JSON objects, comma-separated) to the customer's usual address. */
    private ResultActions checkout(String token, String lines) throws Exception {
        String body = "{\"lines\": [" + lines + "], \"shipTo\": {\"name\": \"A Customer\", "
                + "\"line1\": \"1 Test Row\", \"city\": \"Millbrook\", \"postalCode\": \"MB1 1AA\"}}";
        return mvc.perform(post("/api/orders").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    /** The product's shelves, in location-code order, as the manager sees them. */
    private ResultActions stock(long productId) throws Exception {
        return mvc.perform(get("/api/stock?productId=" + productId)
                .header("Authorization", "Bearer " + login("owen.price@depot.test", "manager-pass-1")))
                .andExpect(status().isOk());
    }

    private String login(String email) throws Exception {
        return login(email, "customer-pass-1");
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
