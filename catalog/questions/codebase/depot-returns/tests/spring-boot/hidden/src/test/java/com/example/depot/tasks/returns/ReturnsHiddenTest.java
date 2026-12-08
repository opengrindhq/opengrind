package com.example.depot.tasks.returns;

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
 * More return cases, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order D-1005 (line 8), not yet received;
 * return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on line 4; the mug
 * costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class ReturnsHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void theReturnsListShowsRequestedReturns() throws Exception {
        getAs(manager(), "/api/returns?status=REQUESTED")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(1))
                .andExpect(jsonPath("$.items[0].id").value(1));
    }

    @Test
    void aPickerReceivingChangesNothing() throws Exception {
        postAs(picker(), "/api/returns/1/receive", null);
        getAs(manager(), "/api/returns/1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("REQUESTED"));
    }

    @Test
    void aCustomerCannotReceiveTheirOwnReturn() throws Exception {
        postAs(customer("tom.weber@mail.test"), "/api/returns/1/receive", null).andExpect(status().isForbidden());
    }

    @Test
    void aCustomerCannotReadAnotherCustomersReturn() throws Exception {
        getAs(customer("june.park@mail.test"), "/api/returns/1").andExpect(status().isForbidden());
    }

    @Test
    void damagedGoodsAreRefundedButNotRestocked() throws Exception {
        String manager = manager();
        postAs(manager, "/api/returns/1/receive", "{\"lines\": [{\"lineId\": 8, \"resellable\": false}]}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.refundCents").value(1500))
                .andExpect(jsonPath("$.lines[0].resellable").value(false));
        getAs(manager, "/api/stock?productId=7").andExpect(jsonPath("$[0].onHand").value(25));
    }

    @Test
    void returningTheWholeOrderRefundsShipping() throws Exception {
        long id = idOf(requestReturn(customer("june.park@mail.test"), 4,
                "{\"lineId\": 6, \"quantity\": 1}, {\"lineId\": 7, \"quantity\": 2}"));
        postAs(manager(), "/api/returns/" + id + "/receive", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.refundCents").value(4995));
    }

    @Test
    void partOfALineIsRefundedAtThePricePaid() throws Exception {
        long id = idOf(requestReturn(customer("aisha.bello@mail.test"), 3, "{\"lineId\": 4, \"quantity\": 1}"));
        postAs(manager(), "/api/returns/" + id + "/receive", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.refundCents").value(1000));
    }

    @Test
    void aReturnAfterTheWindowIsRefused() throws Exception {
        requestReturn(customer("june.park@mail.test"), 1, "{\"lineId\": 1, \"quantity\": 1}")
                .andExpect(status().isConflict());
    }

    @Test
    void aLineCannotBeReturnedBeyondWhatWasBought() throws Exception {
        String aisha = customer("aisha.bello@mail.test");
        requestReturn(aisha, 3, "{\"lineId\": 4, \"quantity\": 2}").andExpect(status().isCreated());
        requestReturn(aisha, 3, "{\"lineId\": 4, \"quantity\": 2}").andExpect(status().isConflict());
    }

    @Test
    void aRejectedItemCanBeReturnedAgain() throws Exception {
        postAs(manager(), "/api/returns/1/reject", "{\"note\": \"Sent without the lid\"}").andExpect(status().isOk());
        requestReturn(customer("tom.weber@mail.test"), 5, "{\"lineId\": 8, \"quantity\": 2}")
                .andExpect(status().isCreated());
    }

    @Test
    void rejectingARefundedReturnIsAConflict() throws Exception {
        postAs(manager(), "/api/returns/2/reject", "{\"note\": \"Too late\"}").andExpect(status().isConflict());
    }

    @Test
    void rejectingAnUnknownReturnIsNotFound() throws Exception {
        postAs(manager(), "/api/returns/99/reject", "{\"note\": \"No such parcel\"}")
                .andExpect(status().isNotFound())
                .andExpect(jsonPath("$.error").isString());
    }

    @Test
    void aPickerCannotRejectAReturn() throws Exception {
        postAs(picker(), "/api/returns/1/reject", "{\"note\": \"No leak found\"}").andExpect(status().isForbidden());
    }

    @Test
    void aRejectNeedsANote() throws Exception {
        postAs(manager(), "/api/returns/1/reject", "{\"note\": \" \"}").andExpect(status().isBadRequest());
    }

    /** A customer asks to return these lines (JSON objects, comma-separated) of an order. */
    private ResultActions requestReturn(String token, long orderId, String lines) throws Exception {
        return postAs(token, "/api/returns",
                "{\"orderId\": " + orderId + ", \"reason\": \"Not what I wanted\", \"lines\": [" + lines + "]}");
    }

    private long idOf(ResultActions created) throws Exception {
        return json.readTree(created.andExpect(status().isCreated()).andReturn().getResponse().getContentAsString())
                .get("id").asLong();
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        var request = post(path).header("Authorization", "Bearer " + token);
        return mvc.perform(body == null ? request : request.contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private String manager() throws Exception {
        return login("owen.price@depot.test", "manager-pass-1");
    }

    private String picker() throws Exception {
        return login("lena.brandt@depot.test", "picker-pass-1");
    }

    private String customer(String email) throws Exception {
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
