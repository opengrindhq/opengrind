package com.example.depot.tasks.stock;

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
 * Stock corrections and the stock list over HTTP, against the seed data in the README. Products: 1 mug, 2 kettle,
 * 3 cutting board, 4 desk lamp, 5 notebook, 6 pen. Locations: 1 A-01, 2 A-02, 3 B-01, 4 B-02, 5 C-01. The clock is
 * fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class StockTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void foundStockIsAddedToTheShelf() throws Exception {
        correct(manager(), 5, 3, 5)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.onHand").value(55))
                .andExpect(jsonPath("$.reserved").value(3))
                .andExpect(jsonPath("$.available").value(52));
    }

    @Test
    void aCorrectionCannotLeaveLessThanIsHeld() throws Exception {
        correct(manager(), 4, 2, -2)
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.error").value("only 1 of DSK-LMP-01 on A-02 are not held for orders"));
    }

    @Test
    void oneProductsStockListsOnlyItsShelves() throws Exception {
        getAs(manager(), "/api/stock?productId=3")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$", hasSize(2)))
                .andExpect(jsonPath("$[0].sku").value("KIT-BRD-03"))
                .andExpect(jsonPath("$[0].locationCode").value("B-02"))
                .andExpect(jsonPath("$[1].sku").value("KIT-BRD-03"))
                .andExpect(jsonPath("$[1].locationCode").value("C-01"));
    }

    @Test
    void aNewShelfIsCreatedForFoundStock() throws Exception {
        correct(manager(), 6, 3, 4)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.locationCode").value("B-01"))
                .andExpect(jsonPath("$.onHand").value(4))
                .andExpect(jsonPath("$.reserved").value(0));
    }

    @Test
    void aPickerCannotCorrectStock() throws Exception {
        correct(picker(), 5, 3, 5).andExpect(status().isForbidden());
    }

    @Test
    void theWholeStockListIsBySkuThenShelf() throws Exception {
        wholeList()
                .andExpect(jsonPath("$", hasSize(11)))
                .andExpect(jsonPath("$[0].sku").value("DSK-LMP-01"))
                .andExpect(jsonPath("$[0].locationCode").value("A-02"));
    }

    /** Sends a count correction: {@code delta} units of a product on a location, by their ids. */
    private ResultActions correct(String token, long productId, long locationId, int delta) throws Exception {
        return mvc.perform(post("/api/stock/adjustments").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON)
                .content("{\"productId\": " + productId + ", \"locationId\": " + locationId + ", \"delta\": " + delta
                        + ", \"reason\": \"stock count\"}"));
    }

    private ResultActions getAs(String token, String path) throws Exception {
        return mvc.perform(get(path).header("Authorization", "Bearer " + token));
    }

    /** Every shelf's stock, as the manager reads it. */
    private ResultActions wholeList() throws Exception {
        return getAs(manager(), "/api/stock").andExpect(status().isOk());
    }

    private String manager() throws Exception {
        return login("owen.price@depot.test", "manager-pass-1");
    }

    private String picker() throws Exception {
        return login("lena.brandt@depot.test", "picker-pass-1");
    }

    private String login(String email, String password) throws Exception {
        String body = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON)
                        .content("{\"email\": \"" + email + "\", \"password\": \"" + password + "\"}"))
                .andExpect(status().isOk()).andReturn().getResponse().getContentAsString();
        return json.readTree(body).get("token").asText();
    }
}
