package sample;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.http.MediaType;
import org.springframework.security.test.context.support.WithMockUser;
import org.springframework.test.annotation.DirtiesContext;
import org.springframework.test.web.servlet.MockMvc;

@SpringBootTest
@AutoConfigureMockMvc
@DirtiesContext
class BookControllerTest {
    @Autowired
    MockMvc mvc;

    @Test
    void listsTheSeededBooks() throws Exception {
        mvc.perform(get("/books")).andExpect(status().isOk()).andExpect(jsonPath("$.length()").value(2));
    }

    @Test
    void missingBookIs404() throws Exception {
        mvc.perform(get("/books/99")).andExpect(status().isNotFound());
    }

    @Test
    @WithMockUser
    void addsABook() throws Exception {
        mvc.perform(post("/books").contentType(MediaType.APPLICATION_JSON).content("{\"title\":\"Small Hours\",\"published\":2020}"))
            .andExpect(status().isCreated())
            .andExpect(jsonPath("$.title").value("Small Hours"));
    }

    // Fails on purpose: the runner's tests check that a failure is reported with its message, file and line.
    @Test
    @WithMockUser
    void rejectsABookWithNoTitle() throws Exception {
        mvc.perform(post("/books").contentType(MediaType.APPLICATION_JSON).content("{\"published\":2020}"))
            .andExpect(status().isUnprocessableEntity());
    }
}
