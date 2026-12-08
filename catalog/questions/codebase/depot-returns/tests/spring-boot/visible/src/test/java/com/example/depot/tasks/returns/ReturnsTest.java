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
 * Returns over HTTP, against the seed data in the README. Return 1 is Tom's, for one of the two bottles on order D-1005 (line 8), not yet received;
 * return 2 is Marco's, refunded. Aisha's order D-1003 has three mugs at 1000 on line 4; the mug
 * costs 1200 now. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class ReturnsTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aPickerCannotReceiveAReturn() throws Exception {
        postAs(picker(), "/api/returns/1/receive", null).andExpect(status().isForbidden());
    }

    @Test
    void theReturnsListFiltersByStatus() throws Exception {
        getAs(manager(), "/api/returns?status=REFUNDED")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(1))
                .andExpect(jsonPath("$.items[0].id").value(2));
    }

    @Test
    void aRefundPaysBackThePricePaid() throws Exception {
        long id = idOf(requestReturn(customer("aisha.bello@mail.test"), 3, "{\"lineId\": 4, \"quantity\": 2}"));
        postAs(manager(), "/api/returns/" + id + "/receive", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("REFUNDED"))
                .andExpect(jsonPath("$.refundCents").value(2000));
    }

    @Test
    void anItemCannotBeReturnedTwice() throws Exception {
        requestReturn(customer("tom.weber@mail.test"), 5, "{\"lineId\": 8, \"quantity\": 2}")
                .andExpect(status().isConflict());
    }

    @Test
    void aCustomerReadsTheirOwnReturn() throws Exception {
        getAs(customer("tom.weber@mail.test"), "/api/returns/1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.orderNumber").value("D-1005"))
                .andExpect(jsonPath("$.status").value("REQUESTED"));
    }

    @Test
    void aManagerReceivesAReturnAndRestocksIt() throws Exception {
        String manager = manager();
        postAs(manager, "/api/returns/1/receive", null)
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("REFUNDED"))
                .andExpect(jsonPath("$.refundCents").value(1500))
                .andExpect(jsonPath("$.lines[0].resellable").value(true));
        getAs(manager, "/api/stock?productId=7")
                .andExpect(jsonPath("$[0].locationCode").value("C-01"))
                .andExpect(jsonPath("$[0].onHand").value(26));
    }

    @Test
    void aManagerRejectsAReturn() throws Exception {
        postAs(manager(), "/api/returns/1/reject", "{\"note\": \"No leak found\"}")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.id").value(1))
                .andExpect(jsonPath("$.status").value("REJECTED"))
                .andExpect(jsonPath("$.note").value("No leak found"));
    }

    @Test
    void aRejectedReturnCannotBeReceived() throws Exception {
        String manager = manager();
        postAs(manager, "/api/returns/1/reject", "{\"note\": \"No leak found\"}").andExpect(status().isOk());
        postAs(manager, "/api/returns/1/receive", null).andExpect(status().isConflict());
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
