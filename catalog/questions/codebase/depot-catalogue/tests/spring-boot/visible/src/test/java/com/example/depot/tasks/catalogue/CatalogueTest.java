package com.example.depot.tasks.catalogue;

import static org.assertj.core.api.Assertions.assertThat;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.put;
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

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * The catalogue over HTTP, against the seed data in the README. Managers add and change products; anyone reads the
 * categories and the products. Kitchen (1) has the mug, the kettle and the oak cutting board (3); Desk (2) the lamp,
 * the notebook and the pen; Outdoor (3) the bottle (7), the tent (8) and the lantern (9), which is no longer sold.
 * The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class CatalogueTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aCategoryWithNothingOnSaleStaysInTheMenu() throws Exception {
        String manager = manager();
        putAs(manager, "/api/products/7", product("Steel water bottle", 1, 1500, true)).andExpect(status().isOk());
        putAs(manager, "/api/products/8", product("Two-person tent", 1, 12900, true)).andExpect(status().isOk());
        getAs(null, "/api/categories")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.length()").value(3))
                .andExpect(jsonPath("$[1].name").value("Kitchen"))
                .andExpect(jsonPath("$[1].productCount").value(5))
                .andExpect(jsonPath("$[2].name").value("Outdoor"))
                .andExpect(jsonPath("$[2].productCount").value(0));
    }

    @Test
    void takingAProductOffSaleHidesItFromTheShop() throws Exception {
        putAs(manager(), "/api/products/3", product("Oak cutting board", 1, 2450, false))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.active").value(false));
        getAs(null, "/api/products?category=1")
                .andExpect(jsonPath("$.total").value(2));
    }

    @Test
    void addingAProductAnswersCreated() throws Exception {
        postAs(manager(), "/api/products",
                "{\"sku\": \"KIT-TPT-04\", \"name\": \"Teapot\", \"categoryId\": 1, \"priceCents\": 2800}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.sku").value("KIT-TPT-04"))
                .andExpect(jsonPath("$.available").value(0));
    }

    @Test
    void aNewPriceAppliesToNewOrdersOnly() throws Exception {
        String manager = manager();
        putAs(manager, "/api/products/1", product("Stoneware mug", 1, 1300, true)).andExpect(status().isOk());
        getAs(manager, "/api/orders/9")
                .andExpect(jsonPath("$.lines[0].unitPriceCents").value(1200));
        JsonNode order = read(postAs(customer(), "/api/orders", "{\"lines\": [{\"productId\": 1, \"quantity\": 1}], "
                + "\"shipTo\": {\"name\": \"June Park\", \"line1\": \"12 Alder Street\", \"city\": \"Millbrook\", "
                + "\"postalCode\": \"MB1 2AA\"}}").andExpect(status().isCreated()));
        assertThat(order.get("lines").get(0).get("unitPriceCents").asInt()).isEqualTo(1300);
    }

    @Test
    void aTakenSkuIsAConflict() throws Exception {
        postAs(manager(), "/api/products",
                "{\"sku\": \"KIT-MUG-01\", \"name\": \"Another mug\", \"categoryId\": 1, \"priceCents\": 900}")
                .andExpect(status().isConflict());
    }

    @Test
    void customersCannotEditProducts() throws Exception {
        putAs(customer(), "/api/products/1", product("Stoneware mug", 1, 100, true))
                .andExpect(status().isForbidden());
    }

    /** A product as PUT /api/products/{id} takes it. */
    private static String product(String name, long categoryId, int priceCents, boolean active) {
        return "{\"name\": \"" + name + "\", \"categoryId\": " + categoryId + ", \"priceCents\": " + priceCents
                + ", \"active\": " + active + "}";
    }

    private JsonNode read(ResultActions done) throws Exception {
        return json.readTree(done.andReturn().getResponse().getContentAsString());
    }

    private ResultActions getAs(String token, String path) throws Exception {
        var request = get(path);
        return mvc.perform(token == null ? request : request.header("Authorization", "Bearer " + token));
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        return mvc.perform(post(path).header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions putAs(String token, String path, String body) throws Exception {
        return mvc.perform(put(path).header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String manager() throws Exception {
        return login("owen.price@depot.test", "manager-pass-1");
    }

    private String customer() throws Exception {
        return login("june.park@mail.test", "customer-pass-1");
    }

    private String login(String email, String password) throws Exception {
        String body = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(body))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
