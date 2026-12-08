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
 * More stock corrections and stock lists, against the seed data in the README. The clock is fixed at Monday
 * 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class StockHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aWriteOffIsTakenOffTheShelf() throws Exception {
        correct(manager(), 1, 1, -3)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.onHand").value(27))
                .andExpect(jsonPath("$.available").value(23));
    }

    @Test
    void writingOffDownToWhatIsHeldIsAllowed() throws Exception {
        correct(manager(), 4, 2, -1)
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.onHand").value(2))
                .andExpect(jsonPath("$.reserved").value(2))
                .andExpect(jsonPath("$.available").value(0));
    }

    @Test
    void theKettleHeldForAPaidOrderCannotBeWrittenOff() throws Exception {
        correct(manager(), 2, 1, -8).andExpect(status().isConflict());
        wholeList().andExpect(jsonPath("$[?(@.sku == 'KIT-KTL-02')].onHand").value(8));
    }

    @Test
    void eachShelfRowNamesItsProduct() throws Exception {
        getAs(manager(), "/api/stock?productId=1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$", hasSize(2)))
                .andExpect(jsonPath("$[0].productId").value(1))
                .andExpect(jsonPath("$[0].sku").value("KIT-MUG-01"))
                .andExpect(jsonPath("$[0].locationCode").value("A-01"))
                .andExpect(jsonPath("$[1].productId").value(1))
                .andExpect(jsonPath("$[1].sku").value("KIT-MUG-01"))
                .andExpect(jsonPath("$[1].locationCode").value("B-02"));
    }

    @Test
    void aCorrectionOnAnEmptyShelfCannotGoBelowZero() throws Exception {
        correct(manager(), 6, 3, -1).andExpect(status().isConflict());
    }

    @Test
    void anUnknownProductIsABadRequest() throws Exception {
        correct(manager(), 99, 3, 5)
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("productId: no product 99"));
    }

    @Test
    void aZeroCorrectionIsRefused() throws Exception {
        correct(manager(), 5, 3, 0)
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("delta: must not be 0"));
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
