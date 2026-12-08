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

/** More products and categories, against the seed data in the README. */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class CatalogueHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void anEmptiedDeskCategoryShowsZero() throws Exception {
        String manager = manager();
        putAs(manager, "/api/products/4", product("Desk lamp", 3, 3200, true)).andExpect(status().isOk());
        putAs(manager, "/api/products/5", product("Dot-grid notebook", 3, 650, true)).andExpect(status().isOk());
        putAs(manager, "/api/products/6", product("Fountain pen", 3, 1800, true)).andExpect(status().isOk());
        getAs(null, "/api/categories")
                .andExpect(jsonPath("$.length()").value(3))
                .andExpect(jsonPath("$[0].name").value("Desk"))
                .andExpect(jsonPath("$[0].productCount").value(0))
                .andExpect(jsonPath("$[2].productCount").value(5));
    }

    @Test
    void theCategoriesCountProductsOnSale() throws Exception {
        getAs(null, "/api/categories")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$[0].name").value("Desk"))
                .andExpect(jsonPath("$[0].productCount").value(3))
                .andExpect(jsonPath("$[1].productCount").value(3))
                .andExpect(jsonPath("$[2].name").value("Outdoor"))
                .andExpect(jsonPath("$[2].productCount").value(2));
    }

    @Test
    void puttingAProductBackOnSaleListsIt() throws Exception {
        putAs(manager(), "/api/products/9", product("Camping lantern", 3, 2200, true))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.active").value(true));
        getAs(null, "/api/products?q=lantern")
                .andExpect(jsonPath("$.total").value(1));
    }

    @Test
    void theCategoryCountsFollowAProductTakenOffSale() throws Exception {
        putAs(manager(), "/api/products/3", product("Oak cutting board", 1, 2450, false)).andExpect(status().isOk());
        getAs(null, "/api/categories")
                .andExpect(jsonPath("$[1].name").value("Kitchen"))
                .andExpect(jsonPath("$[1].productCount").value(2));
    }

    @Test
    void aProductOffSaleCannotBeOrdered() throws Exception {
        putAs(manager(), "/api/products/6", product("Fountain pen", 2, 1800, false)).andExpect(status().isOk());
        postAs(customer(), "/api/orders", "{\"lines\": [{\"productId\": 6, \"quantity\": 1}], "
                + "\"shipTo\": {\"name\": \"June Park\", \"line1\": \"12 Alder Street\", \"city\": \"Millbrook\", "
                + "\"postalCode\": \"MB1 2AA\"}}")
                .andExpect(status().isBadRequest());
    }

    @Test
    void aNewProductAnswersCreatedWithItsCategory() throws Exception {
        postAs(manager(), "/api/products",
                "{\"sku\": \"DSK-RUL-04\", \"name\": \"Steel ruler\", \"categoryId\": 2, \"priceCents\": 450}")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.categoryName").value("Desk"))
                .andExpect(jsonPath("$.active").value(true));
    }

    @Test
    void aProductPageShowsItsCategoryAndStock() throws Exception {
        getAs(null, "/api/products/4")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.categoryName").value("Desk"))
                .andExpect(jsonPath("$.available").value(1));
    }

    @Test
    void aProductNoLongerSoldStillHasAPage() throws Exception {
        getAs(null, "/api/products/9")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.active").value(false))
                .andExpect(jsonPath("$.available").value(1));
    }

    @Test
    void anUnknownProductPageIsNotFound() throws Exception {
        getAs(null, "/api/products/99")
                .andExpect(status().isNotFound())
                .andExpect(jsonPath("$.error").exists());
    }

    @Test
    void aBadSkuIsRefused() throws Exception {
        postAs(manager(), "/api/products",
                "{\"sku\": \"KIT-TEAPOT\", \"name\": \"Teapot\", \"categoryId\": 1, \"priceCents\": 2800}")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("sku: must look like KIT-MUG-01"));
    }

    @Test
    void aNewProductCanBeReadBack() throws Exception {
        JsonNode created = read(postAs(manager(), "/api/products",
                "{\"sku\": \"OUT-MAT-04\", \"name\": \"Sleeping mat\", \"categoryId\": 3, \"priceCents\": 3400}"));
        getAs(null, "/api/products/" + created.get("id").asLong())
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.name").value("Sleeping mat"))
                .andExpect(jsonPath("$.categoryName").value("Outdoor"));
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
