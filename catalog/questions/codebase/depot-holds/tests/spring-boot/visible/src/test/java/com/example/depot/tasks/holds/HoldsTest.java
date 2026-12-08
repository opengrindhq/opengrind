package com.example.depot.tasks.holds;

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
 * Holds, payment and cancelling over HTTP, against the seed data in the README. D-1009 (id 9) is June's paid
 * order of four mugs held on A-01; D-1013 (id 13) is June's, reserved until 09:20; D-1014 (id 14) is Marco's,
 * reserved until 08:30; D-1007 (id 7) is Aisha's, picked. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class HoldsTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void releaseNowExpiresHoldsThatRanOut() throws Exception {
        releaseNow().andExpect(status().isOk()).andExpect(jsonPath("$.released").value(1));
        order(14).andExpect(jsonPath("$.status").value("EXPIRED"));
    }

    @Test
    void aHoldThatRanOutCannotBePaid() throws Exception {
        pay(customer("marco.diaz@mail.test"), 14).andExpect(status().isConflict());
        order(14).andExpect(jsonPath("$.status").value("RESERVED"));
    }

    @Test
    void cancellingAPaidOrderRefundsIt() throws Exception {
        cancel(customer("june.park@mail.test"), 9)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("CANCELLED"));
        todaysSales().andExpect(jsonPath("$.refundsCents").value(5295));
    }

    @Test
    void cancellingFreesTheHeldStock() throws Exception {
        cancel(customer("june.park@mail.test"), 9).andExpect(status().isOk());
        shelves(1)
                .andExpect(jsonPath("$[0].locationCode").value("A-01"))
                .andExpect(jsonPath("$[0].onHand").value(30))
                .andExpect(jsonPath("$[0].reserved").value(0));
    }

    @Test
    void aHoldStillRunningCanBePaid() throws Exception {
        pay(customer("june.park@mail.test"), 13)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("PAID"));
    }

    @Test
    void aPickedOrderCannotBeCancelled() throws Exception {
        cancel(customer("aisha.bello@mail.test"), 7).andExpect(status().isConflict());
    }

    private static final String SHIP_TO =
            "{\"name\": \"A Customer\", \"line1\": \"1 Test Row\", \"city\": \"Millbrook\", \"postalCode\": \"MB1 1AA\"}";

    /** Places an order with these lines (JSON objects, comma-separated) and returns its id. */
    private long placeOrder(String token, String lines) throws Exception {
        String body = postAs(token, "/api/orders", "{\"lines\": [" + lines + "], \"shipTo\": " + SHIP_TO + "}")
                .andExpect(status().isCreated()).andReturn().getResponse().getContentAsString();
        return json.readTree(body).get("id").asLong();
    }

    private ResultActions pay(String token, long orderId) throws Exception {
        return postAs(token, "/api/orders/" + orderId + "/pay", "{\"paymentReference\": \"PAY-0001\"}");
    }

    private ResultActions cancel(String token, long orderId) throws Exception {
        return postAs(token, "/api/orders/" + orderId + "/cancel", null);
    }

    private ResultActions releaseNow() throws Exception {
        return postAs(admin(), "/api/admin/reservations/release", null);
    }

    /** The order as the manager reads it. */
    private ResultActions order(long orderId) throws Exception {
        return getAs(manager(), "/api/orders/" + orderId).andExpect(status().isOk());
    }

    /** The sales report for Monday 15 March 2027. */
    private ResultActions todaysSales() throws Exception {
        return getAs(manager(), "/api/reports/sales?from=2027-03-15&to=2027-03-15").andExpect(status().isOk());
    }

    /** A product's shelves, in location-code order. */
    private ResultActions shelves(long productId) throws Exception {
        return getAs(manager(), "/api/stock?productId=" + productId).andExpect(status().isOk());
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        var request = post(path).header("Authorization", "Bearer " + token);
        return mvc.perform(body == null ? request : request.contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private String admin() throws Exception {
        return login("admin@depot.test", "admin-pass-1");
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
