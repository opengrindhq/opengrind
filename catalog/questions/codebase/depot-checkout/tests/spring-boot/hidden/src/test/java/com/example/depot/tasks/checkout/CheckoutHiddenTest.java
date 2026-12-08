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
 * More checkout cases, against the seed data in the README. The clock is fixed at Monday
 * 15 March 2027, 09:00 UTC. Products: 1 mug, 3 cutting board, 4 desk lamp, 5 notebook, 6 pen.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class CheckoutHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aBigOrderUsesEveryShelfItNeeds() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 1, \"quantity\": 30}")
                .andExpect(status().isCreated());
        stock(1).andExpect(jsonPath("$[0].reserved").value(30))
                .andExpect(jsonPath("$[1].locationCode").value("B-02"))
                .andExpect(jsonPath("$[1].reserved").value(4));
    }

    @Test
    void aProductsAvailabilityLeavesOutHeldStock() throws Exception {
        mvc.perform(get("/api/products/4"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.available").value(1));
    }

    @Test
    void twoLinesOfOneProductCountTogether() throws Exception {
        checkout(login("marco.diaz@mail.test"), "{\"productId\": 4, \"quantity\": 1}, {\"productId\": 4, \"quantity\": 1}")
                .andExpect(status().isConflict());
    }

    @Test
    void aZeroQuantityAmongGoodLinesIsRejected() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 5, \"quantity\": 2}, {\"productId\": 6, \"quantity\": 0}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void aNegativeQuantityIsRejected() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 1, \"quantity\": -1}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void aCancelledOrderGivesItsStockBack() throws Exception {
        mvc.perform(post("/api/orders/13/cancel").header("Authorization", "Bearer " + login("june.park@mail.test")))
                .andExpect(status().isOk());
        checkout(login("marco.diaz@mail.test"), "{\"productId\": 4, \"quantity\": 3}")
                .andExpect(status().isCreated());
    }

    @Test
    void anUnknownProductIsRefused() throws Exception {
        checkout(login("june.park@mail.test"), "{\"productId\": 99, \"quantity\": 1}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void aSplitOrderIsPickedFromBothShelves() throws Exception {
        String marco = login("marco.diaz@mail.test");
        long id = json.readTree(checkout(marco, "{\"productId\": 3, \"quantity\": 7}")
                .andExpect(status().isCreated()).andReturn().getResponse().getContentAsString()).get("id").asLong();
        mvc.perform(post("/api/orders/" + id + "/pay").header("Authorization", "Bearer " + marco)
                        .contentType(MediaType.APPLICATION_JSON).content("{\"paymentReference\": \"PAY-77\"}"))
                .andExpect(status().isOk());
        mvc.perform(post("/api/orders/" + id + "/pick")
                        .header("Authorization", "Bearer " + login("lena.brandt@depot.test", "picker-pass-1")))
                .andExpect(status().isOk());
        stock(3).andExpect(jsonPath("$[0].onHand").value(0))
                .andExpect(jsonPath("$[0].reserved").value(0))
                .andExpect(jsonPath("$[1].onHand").value(3))
                .andExpect(jsonPath("$[1].reserved").value(0));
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
