package com.example.clinic.tasks.visits;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.UUID;

import org.hamcrest.Matchers;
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
 * More checks on a patient's own list of visits. The clinic's clock is fixed at Monday 15 March
 * 2027, 09:00 clinic time. Ana Silva has four visits in the README's seed table.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class MyVisitsHiddenTest {

    static final long OKAFOR = 1;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void aCancelledVisitKeepsItsPlaceInTime() throws Exception {
        String me = newPatient();
        book(me, OKAFOR, "2027-03-26T10:00:00").andExpect(status().isCreated());
        book(me, OKAFOR, "2027-03-17T10:00:00").andExpect(status().isCreated());
        String monday = book(me, OKAFOR, "2027-03-22T10:00:00")
                .andExpect(status().isCreated())
                .andReturn().getResponse().getContentAsString();
        long id = json.readTree(monday).get("id").asLong();
        mvc.perform(post("/api/appointments/" + id + "/cancel").header("Authorization", "Bearer " + me))
                .andExpect(status().isOk());
        mine(me, "")
                .andExpect(jsonPath("$.items[*].startsAt").value(
                        Matchers.contains("2027-03-17T10:00:00", "2027-03-22T10:00:00", "2027-03-26T10:00:00")))
                .andExpect(jsonPath("$.items[*].status").value(Matchers.contains("BOOKED", "CANCELLED", "BOOKED")));
    }

    @Test
    void theTotalIsTheSameOnEveryPage() throws Exception {
        mine(signIn("ana.silva@clinic.test", "patient-pass-1"), "?page=2&size=3")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.total").value(4));
    }

    @Test
    void aSizeOverFiftyIsRejected() throws Exception {
        mine(signIn("ana.silva@clinic.test", "patient-pass-1"), "?size=51").andExpect(status().isBadRequest());
    }

    @Test
    void theLastPageHoldsWhatIsLeft() throws Exception {
        mine(signIn("ana.silva@clinic.test", "patient-pass-1"), "?page=2&size=3")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.items[*].id").value(Matchers.contains(18)));
    }

    @Test
    void theSizeDefaultsToTen() throws Exception {
        String me = newPatient();
        for (String day : new String[] {"2027-03-16", "2027-03-18"}) {
            for (String time : new String[] {"09:00", "09:30", "10:00", "10:30", "11:00", "11:30"}) {
                if (day.equals("2027-03-18") && time.equals("11:30")) {
                    continue;
                }
                book(me, OKAFOR, day + "T" + time + ":00").andExpect(status().isCreated());
            }
        }
        mine(me, "")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.size").value(10))
                .andExpect(jsonPath("$.items.length()").value(10));
    }

    private ResultActions mine(String token, String query) throws Exception {
        return mvc.perform(get("/api/appointments/mine" + query).header("Authorization", "Bearer " + token));
    }

    private ResultActions book(String token, long doctorId, String startsAt) throws Exception {
        String body = "{\"doctorId\":" + doctorId + ",\"startsAt\":\"" + startsAt + "\",\"reason\":\"Check-up\"}";
        return mvc.perform(post("/api/appointments").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private String signIn(String email, String password) throws Exception {
        String login = "{\"email\":\"" + email + "\",\"password\":\"" + password + "\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(login))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }

    /** Signs up a new patient and returns their token. */
    private String newPatient() throws Exception {
        String email = "p-" + UUID.randomUUID() + "@example.test";
        String account = "{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Test Patient\"}";
        mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(account))
                .andExpect(status().isCreated());
        return signIn(email, "long-enough-1");
    }
}
