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

import com.example.depot.support.QueryCounter;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;

import jakarta.persistence.EntityManager;

/** More searches, categories and pages, against the seed data in the README. */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class SearchHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Autowired
    EntityManager entityManager;

    @Test
    void aSkuSearchTotalMatchesItsItems() throws Exception {
        JsonNode page = read("/api/products?q=KIT-&size=2");
        assertThat(page.get("total").asLong()).isEqualTo(3);
        assertThat(names(page)).containsExactly("Kettle, 1.5 litres", "Oak cutting board");
    }

    @Test
    void theSecondPageOfACategoryCarriesOn() throws Exception {
        JsonNode page = read("/api/products?category=1&size=1&page=2");
        assertThat(page.get("total").asLong()).isEqualTo(3);
        assertThat(names(page)).containsExactly("Oak cutting board");
    }

    @Test
    void aCategorySearchCountsOnlyThatCategory() throws Exception {
        JsonNode page = read("/api/products?category=3&q=te&size=1");
        assertThat(page.get("total").asLong()).isEqualTo(2);
        assertThat(names(page)).containsExactly("Steel water bottle");
    }

    @Test
    void aSearchedProductShowsHowManyAreLeft() throws Exception {
        JsonNode items = read("/api/products?q=tent").get("items");
        assertThat(items).hasSize(1);
        assertThat(items.get(0).get("available").asLong()).isEqualTo(1);
    }

    @Test
    void aKitchenPageShowsEachProductsOwnStock() throws Exception {
        JsonNode items = read("/api/products?category=1").get("items");
        assertThat(items.get(0).get("available").asLong()).isEqualTo(7);
        assertThat(items.get(1).get("available").asLong()).isEqualTo(10);
        assertThat(items.get(2).get("available").asLong()).isEqualTo(36);
    }

    @Test
    void aNameSearchIgnoresCase() throws Exception {
        assertThat(names(read("/api/products?q=MUG"))).containsExactly("Stoneware mug");
    }

    @Test
    void aPagePastTheEndIsEmpty() throws Exception {
        JsonNode page = read("/api/products?page=3&size=4");
        assertThat(page.get("total").asLong()).isEqualTo(8);
        assertThat(page.get("items")).isEmpty();
    }

    @Test
    void aPageOfProductsTakesAHandfulOfQueries() throws Exception {
        entityManager.flush();
        entityManager.clear();
        QueryCounter.reset();
        read("/api/products?size=20");
        assertThat(QueryCounter.count()).as("queries for a page of eight products").isLessThanOrEqualTo(7);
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
