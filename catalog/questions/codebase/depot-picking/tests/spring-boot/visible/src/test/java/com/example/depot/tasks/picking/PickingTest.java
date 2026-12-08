package com.example.depot.tasks.picking;

import static org.hamcrest.Matchers.contains;
import static org.hamcrest.Matchers.hasSize;
import static org.hamcrest.Matchers.not;
import static org.hamcrest.Matchers.hasItem;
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
 * The picking floor over HTTP, against the seed data in the README. D-1007 (id 7) is Aisha's, picked; D-1008
 * (id 8) is Tom's, paid, one kettle held on A-01; D-1009 (id 9) is June's, paid; D-1013 (id 13) is June's,
 * reserved. Lena Brandt is a picker. Products: 2 kettle, 3 cutting board. The clock is fixed at Monday 15 March
 * 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class PickingTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aCustomerCannotPickAnOrder() throws Exception {
        pick(customer("june.park@mail.test"), 9).andExpect(status().isForbidden());
    }

    @Test
    void aShipmentNeedsATrackingCode() throws Exception {
        ship(picker(), 7, "standard", "").andExpect(status().isBadRequest());
        order(7).andExpect(jsonPath("$.status").value("PICKED"));
    }

    @Test
    void pickingTakesTheUnitsOffTheShelf() throws Exception {
        pick(picker(), 8).andExpect(status().isOk());
        shelves(2)
                .andExpect(jsonPath("$[0].locationCode").value("A-01"))
                .andExpect(jsonPath("$[0].onHand").value(7))
                .andExpect(jsonPath("$[0].reserved").value(0));
    }

    @Test
    void shippingRecordsTheCarrierAndTrackingCode() throws Exception {
        ship(picker(), 7, "standard", "TRK-1007")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("SHIPPED"))
                .andExpect(jsonPath("$.carrier").value("standard"))
                .andExpect(jsonPath("$.trackingCode").value("TRK-1007"));
    }

    @Test
    void aPickerPicksAPaidOrder() throws Exception {
        pick(picker(), 9)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("PICKED"))
                .andExpect(jsonPath("$.pickedAt").value("2027-03-15T09:00:00Z"));
    }

    @Test
    void anUnpaidOrderCannotBePicked() throws Exception {
        pick(picker(), 13).andExpect(status().isConflict());
    }

    @Test
    void aCustomersPaidOrderGoesAllTheWayToShipped() throws Exception {
        long id = placeAndPay(customer("tom.weber@mail.test"), "{\"productId\": 5, \"quantity\": 2}");
        String token = picker();
        pick(token, id).andExpect(jsonPath("$.status").value("PICKED"));
        ship(token, id, "standard", "TRK-2001").andExpect(jsonPath("$.status").value("SHIPPED"));
        order(id).andExpect(jsonPath("$.status").value("SHIPPED"));
    }

    @Test
    void theQueueListsPaidOrdersLongestPaidFirst() throws Exception {
        queue(picker())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[*].number").value(contains("D-1008", "D-1009", "D-1010", "D-1016")));
    }

    @Test
    void eachTicketShowsTheShelfToPickFrom() throws Exception {
        queue(picker())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[0].number").value("D-1008"))
                .andExpect(jsonPath("$[0].orderId").value(8))
                .andExpect(jsonPath("$[0].picks", hasSize(1)))
                .andExpect(jsonPath("$[0].picks[0].lineId").value(12))
                .andExpect(jsonPath("$[0].picks[0].sku").value("KIT-KTL-02"))
                .andExpect(jsonPath("$[0].picks[0].name").value("Kettle, 1.5 litres"))
                .andExpect(jsonPath("$[0].picks[0].locationCode").value("A-01"))
                .andExpect(jsonPath("$[0].picks[0].quantity").value(1));
    }

    @Test
    void aLineHeldOnTwoShelvesHasTwoPicks() throws Exception {
        long id = placeAndPay(customer("aisha.bello@mail.test"), "{\"productId\": 3, \"quantity\": 7}");
        String ticket = "$[?(@.orderId == " + id + ")]";
        queue(picker())
                .andExpect(status().isOk())
                .andExpect(jsonPath(ticket + ".picks[*].locationCode").value(contains("B-02", "C-01")))
                .andExpect(jsonPath(ticket + ".picks[*].quantity").value(contains(4, 3)));
    }

    @Test
    void aPickedOrderLeavesTheQueue() throws Exception {
        String token = picker();
        pick(token, 8).andExpect(status().isOk());
        queue(token)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[*].number").value(contains("D-1009", "D-1010", "D-1016")));
    }

    @Test
    void anUnpaidOrderIsNotInTheQueue() throws Exception {
        queue(picker())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[*].orderId").value(not(hasItem(13))))
                .andExpect(jsonPath("$[*].orderId").value(not(hasItem(14))));
    }

    @Test
    void customersCannotReadThePickingQueue() throws Exception {
        queue(customer("june.park@mail.test")).andExpect(status().isForbidden());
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
