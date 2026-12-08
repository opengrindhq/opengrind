package com.example.depot.tasks.search;

import static org.assertj.core.api.Assertions.assertThat;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.ArrayList;
import java.util.List;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.ActiveProfiles;
import org.springframework.test.web.servlet.MockMvc;
import org.springframework.transaction.annotation.Transactional;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

/**
 * The shop window's product list over HTTP, against the seed data in the README. Anyone may read it, so these tests
 * send no token. Eight products are on sale: three in Kitchen (1), three in Desk (2) and two in Outdoor (3); the
 * camping lantern is no longer sold. The clock is fixed at Monday 15 March 2027, 09:00 UTC.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class SearchTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aPartialSkuFindsItsProducts() throws Exception {
        JsonNode page = read("/api/products?q=KIT-");
        assertThat(names(page)).containsExactly("Kettle, 1.5 litres", "Oak cutting board", "Stoneware mug");
    }

    @Test
    void aSkuSearchIgnoresCase() throws Exception {
        JsonNode page = read("/api/products?q=dsk-lmp");
        assertThat(page.get("items")).hasSize(1);
        assertThat(page.get("items").get(0).get("sku").asText()).isEqualTo("DSK-LMP-01");
    }

    @Test
    void aCategoryPageCountsOnlyThatCategory() throws Exception {
        JsonNode page = read("/api/products?category=2&size=2");
        assertThat(page.get("total").asLong()).isEqualTo(3);
        assertThat(names(page)).containsExactly("Desk lamp", "Dot-grid notebook");
    }

    @Test
    void eachProductShowsHowManyAreLeft() throws Exception {
        JsonNode items = read("/api/products").get("items");
        assertThat(items.get(0).get("name").asText()).isEqualTo("Desk lamp");
        assertThat(items.get(0).get("available").asLong()).isEqualTo(1);
        assertThat(items.get(1).get("available").asLong()).isEqualTo(47);
        assertThat(items.get(2).get("available").asLong()).isEqualTo(12);
    }

    @Test
    void theProductsAreListedByName() throws Exception {
        JsonNode page = read("/api/products");
        assertThat(page.get("total").asLong()).isEqualTo(8);
        assertThat(names(page)).startsWith("Desk lamp", "Dot-grid notebook", "Fountain pen");
    }

    @Test
    void aProductNoLongerSoldIsNotListed() throws Exception {
        JsonNode page = read("/api/products?q=lantern");
        assertThat(page.get("total").asLong()).isZero();
        assertThat(page.get("items")).isEmpty();
    }

    private JsonNode read(String path) throws Exception {
        return json.readTree(mvc.perform(get(path)).andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString());
    }

    private static List<String> names(JsonNode page) {
        List<String> names = new ArrayList<>();
        page.get("items").forEach(item -> names.add(item.get("name").asText()));
        return names;
    }
}
