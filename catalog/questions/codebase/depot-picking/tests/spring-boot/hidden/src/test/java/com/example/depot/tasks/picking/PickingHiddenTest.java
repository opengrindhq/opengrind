package com.example.depot.tasks.picking;

import static org.hamcrest.Matchers.hasSize;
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
 * More picking cases, against the seed data in the README. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class PickingHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aCustomerCannotShipAnOrder() throws Exception {
        ship(customer("aisha.bello@mail.test"), 7, "standard", "TRK-1007").andExpect(status().isForbidden());
    }

    @Test
    void aShipmentWithoutATrackingCodeIsRefused() throws Exception {
        postAs(picker(), "/api/orders/7/ship", "{\"carrier\": \"standard\"}").andExpect(status().isBadRequest());
    }

    @Test
    void aBlankTrackingCodeLeavesTheOrderPicked() throws Exception {
        ship(picker(), 7, "standard", "   ").andExpect(status().isBadRequest());
        order(7).andExpect(jsonPath("$.status").value("PICKED"));
    }

    @Test
    void aSplitOrderIsTakenOffBothShelves() throws Exception {
        long id = placeAndPay(customer("aisha.bello@mail.test"), "{\"productId\": 3, \"quantity\": 7}");
        pick(picker(), id).andExpect(status().isOk());
        shelves(3)
                .andExpect(jsonPath("$[0].locationCode").value("B-02"))
                .andExpect(jsonPath("$[0].onHand").value(0))
                .andExpect(jsonPath("$[0].reserved").value(0))
                .andExpect(jsonPath("$[1].locationCode").value("C-01"))
                .andExpect(jsonPath("$[1].onHand").value(3))
                .andExpect(jsonPath("$[1].reserved").value(0));
    }

    @Test
    void aShippedOrderReadsBackItsTrackingCode() throws Exception {
        ship(picker(), 7, "express", "TRK-7007").andExpect(status().isOk());
        getAs(customer("aisha.bello@mail.test"), "/api/orders/7")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.carrier").value("express"))
                .andExpect(jsonPath("$.trackingCode").value("TRK-7007"));
    }

    @Test
    void theQueueShowsWhoOrderedAndWhenTheyPaid() throws Exception {
        queue(picker())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[0].number").value("D-1008"))
                .andExpect(jsonPath("$[0].customerName").value("Tom Weber"))
                .andExpect(jsonPath("$[0].paidAt").value("2027-03-12T14:05:00Z"));
    }

    @Test
    void aManagerReadsTheQueueToo() throws Exception {
        queue(manager())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$", hasSize(4)));
    }

    private static final String SHIP_TO =
            "{\"name\": \"A Customer\", \"line1\": \"1 Test Row\", \"city\": \"Millbrook\", \"postalCode\": \"MB1 1AA\"}";

    /** A customer places an order with these lines (JSON objects, comma-separated) and pays for it; returns its id. */
    private long placeAndPay(String token, String lines) throws Exception {
        String body = postAs(token, "/api/orders", "{\"lines\": [" + lines + "], \"shipTo\": " + SHIP_TO + "}")
                .andExpect(status().isCreated()).andReturn().getResponse().getContentAsString();
        long id = json.readTree(body).get("id").asLong();
        pay(token, id).andExpect(status().isOk());
        return id;
    }

    private ResultActions pay(String token, long orderId) throws Exception {
        return postAs(token, "/api/orders/" + orderId + "/pay", "{\"paymentReference\": \"PAY-0001\"}");
    }

    private ResultActions pick(String token, long orderId) throws Exception {
        return postAs(token, "/api/orders/" + orderId + "/pick", null);
    }

    private ResultActions ship(String token, long orderId, String carrier, String trackingCode) throws Exception {
        return postAs(token, "/api/orders/" + orderId + "/ship",
                "{\"carrier\": \"" + carrier + "\", \"trackingCode\": \"" + trackingCode + "\"}");
    }

    private ResultActions queue(String token) throws Exception {
        return getAs(token, "/api/picking/queue");
    }

    /** A product's shelves, in location-code order, as the manager reads them. */
    private ResultActions shelves(long productId) throws Exception {
        return getAs(manager(), "/api/stock?productId=" + productId).andExpect(status().isOk());
    }

    /** The order as the manager reads it. */
    private ResultActions order(long orderId) throws Exception {
        return getAs(manager(), "/api/orders/" + orderId).andExpect(status().isOk());
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        var request = post(path).header("Authorization", "Bearer " + token);
        return mvc.perform(body == null ? request : request.contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private String picker() throws Exception {
        return login("lena.brandt@depot.test", "picker-pass-1");
    }

    private String manager() throws Exception {
        return login("owen.price@depot.test", "manager-pass-1");
    }

    private String customer(String email) throws Exception {
        return login(email, "customer-pass-1");
    }

    private String login(String email, String password) throws Exception {
        String body = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON)
                        .content("{\"email\": \"" + email + "\", \"password\": \"" + password + "\"}"))
                .andExpect(status().isOk()).andReturn().getResponse().getContentAsString();
        return json.readTree(body).get("token").asText();
    }
}
