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
 * The warehouse's orders list over HTTP, against the seed data in the README. The seed has sixteen orders, D-1001 to D-1016; newest first they start D-1013, D-1014, D-1016.
 * QueryCounter counts the SQL statements a request sends.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class OrderListTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Autowired
    EntityManager entityManager;

    @Test
    void aPageOfTwelveOrdersTakesAHandfulOfQueries() throws Exception {
        String token = manager();
        int queries = queriesFor(token, "/api/orders?size=12");
        assertThat(queries).as("queries for a page of 12 orders").isLessThanOrEqualTo(6);
    }

    @Test
    void anOrdersItemCountAddsUpItsUnits() throws Exception {
        getAs(manager(), "/api/orders?status=PAID")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.items[2].number").value("D-1009"))
                .andExpect(jsonPath("$.items[2].itemCount").value(4));
    }

    @Test
    void theOrdersListIsNewestFirst() throws Exception {
        getAs(manager(), "/api/orders?size=3")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(16))
                .andExpect(jsonPath("$.items[0].number").value("D-1013"))
                .andExpect(jsonPath("$.items[1].number").value("D-1014"))
                .andExpect(jsonPath("$.items[2].number").value("D-1016"));
    }

    @Test
    void eachOrderInTheListShowsItsLines() throws Exception {
        getAs(manager(), "/api/orders?page=4&size=4")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.items[0].number").value("D-1003"))
                .andExpect(jsonPath("$.items[0].customerName").value("Aisha Bello"))
                .andExpect(jsonPath("$.items[0].totalCents").value(6900))
                .andExpect(jsonPath("$.items[0].lines.length()").value(2))
                .andExpect(jsonPath("$.items[0].lines[0].sku").value("KIT-MUG-01"))
                .andExpect(jsonPath("$.items[0].lines[0].quantity").value(3))
                .andExpect(jsonPath("$.items[0].lines[1].sku").value("KIT-KTL-02"));
    }

    @Test
    void filteringByStatusListsOnlyThoseOrders() throws Exception {
        getAs(manager(), "/api/orders?status=PAID")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(4))
                .andExpect(jsonPath("$.items[0].number").value("D-1016"))
                .andExpect(jsonPath("$.items[3].number").value("D-1008"));
    }

    @Test
    void customersCannotReadTheOrdersList() throws Exception {
        getAs(login("june.park@mail.test", "customer-pass-1"), "/api/orders").andExpect(status().isForbidden());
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
