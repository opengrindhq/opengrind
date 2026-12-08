package com.example.notes;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.autoconfigure.web.servlet.AutoConfigureMockMvc;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.http.MediaType;
import org.springframework.test.annotation.DirtiesContext;
import org.springframework.test.web.servlet.MockMvc;

@SpringBootTest
@AutoConfigureMockMvc
@DirtiesContext(classMode = DirtiesContext.ClassMode.AFTER_EACH_TEST_METHOD)
class NotesTaskTest {
    @Autowired
    MockMvc mvc;

    private void create(String title) throws Exception {
        mvc.perform(post("/api/notes").contentType(MediaType.APPLICATION_JSON).content("{\"title\":\"" + title + "\"}"));
    }

    @Test
    void createsANote() throws Exception {
        mvc.perform(post("/api/notes").contentType(MediaType.APPLICATION_JSON).content("{\"title\":\"Plan\"}"))
            .andExpect(status().isCreated())
            .andExpect(jsonPath("$.title").value("Plan"));
    }

    @Test
    void listsNotesNewestFirst() throws Exception {
        create("first");
        create("second");
        mvc.perform(get("/api/notes")).andExpect(jsonPath("$[0].title").value("second"));
    }

    @Test
    void rejectsAnEmptyTitle() throws Exception {
        mvc.perform(post("/api/notes").contentType(MediaType.APPLICATION_JSON).content("{\"title\":\"\"}"))
            .andExpect(status().isBadRequest());
    }

    @Test
    void archivesANote() throws Exception {
        create("old");
        mvc.perform(post("/api/notes/1/archive"))
            .andExpect(status().isOk())
            .andExpect(jsonPath("$.archived").value(true));
    }
}
