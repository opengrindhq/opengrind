package com.example.depot.tasks.orderlist;

import static org.assertj.core.api.Assertions.assertThat;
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

import com.example.depot.support.QueryCounter;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

import jakarta.persistence.EntityManager;

/**
 * More cases of the orders lists, against the seed data in the README. The seed has sixteen orders, D-1001 to D-1016; newest first they start D-1013, D-1014, D-1016.
 * QueryCounter counts the SQL statements a request sends.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class OrderListHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Autowired
    EntityManager entityManager;

    @Test
    void aSmallPageAndALargePageTakeTheSameQueries() throws Exception {
        String token = manager();
        int large = queriesFor(token, "/api/orders?size=12");
        int small = queriesFor(token, "/api/orders?page=8&size=2");
        assertThat(large).as("queries for 12 orders, against 2").isEqualTo(small);
    }

    @Test
    void aCustomersOwnListTakesAHandfulOfQueries() throws Exception {
        String token = login("june.park@mail.test", "customer-pass-1");
        assertThat(queriesFor(token, "/api/orders/mine")).isLessThanOrEqualTo(6);
    }

    @Test
    void everyOrdersItemCountMatchesItsLines() throws Exception {
        for (JsonNode order : read(manager(), "/api/orders?size=20").get("items")) {
            int units = 0;
            for (JsonNode line : order.get("lines")) {
                units += line.get("quantity").asInt();
            }
            assertThat(order.get("itemCount").asInt()).as(order.get("number").asText()).isEqualTo(units);
        }
    }

    @Test
    void aCustomersOwnOrdersCountTheirUnits() throws Exception {
        getAs(login("june.park@mail.test", "customer-pass-1"), "/api/orders/mine")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.items[0].number").value("D-1013"))
                .andExpect(jsonPath("$.items[0].itemCount").value(2));
    }

    @Test
    void theSecondPageCarriesOnFromTheFirst() throws Exception {
        getAs(manager(), "/api/orders?page=2&size=5")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.page").value(2))
                .andExpect(jsonPath("$.items.length()").value(5))
                .andExpect(jsonPath("$.items[0].number").value("D-1008"));
    }

    @Test
    void aPagePastTheEndIsEmpty() throws Exception {
        getAs(manager(), "/api/orders?page=5&size=5")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(16))
                .andExpect(jsonPath("$.items.length()").value(0));
    }

    @Test
    void pickersCanReadTheList() throws Exception {
        getAs(login("lena.brandt@depot.test", "picker-pass-1"), "/api/orders?status=PICKED")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(1))
                .andExpect(jsonPath("$.items[0].number").value("D-1007"));
    }

    /**
     * How many queries the request takes. The test's transaction spans every request, so what an
     * earlier request loaded is cleared first and can't save this one a query.
     */
    private int queriesFor(String token, String path) throws Exception {
        entityManager.flush();
        entityManager.clear();
        QueryCounter.reset();
        getAs(token, path).andExpect(status().isOk());
        return QueryCounter.count();
    }

    private JsonNode read(String token, String path) throws Exception {
        return json.readTree(getAs(token, path).andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString());
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    private String manager() throws Exception {
        return login("owen.price@depot.test", "manager-pass-1");
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
