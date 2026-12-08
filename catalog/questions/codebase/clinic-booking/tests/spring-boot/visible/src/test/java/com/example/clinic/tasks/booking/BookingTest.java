package com.example.clinic.tasks.booking;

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
 * Booking appointments, over HTTP. The clinic's clock is fixed at Monday 15 March 2027, 09:00
 * clinic time (see application-test.properties). Dr Okafor (doctor 1) sees patients Monday to
 * Friday, 09:00-12:00, in 30-minute slots.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class BookingTest {

    static final long OKAFOR = 1;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void bookingTheSlotRightAfterAnotherSucceeds() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
        book(newPatient(), OKAFOR, "2027-03-16T10:30:00")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.startsAt").value("2027-03-16T10:30:00"))
                .andExpect(jsonPath("$.endsAt").value("2027-03-16T11:00:00"));
    }

    @Test
    void theSameSlotCannotBeBookedTwice() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00")
                .andExpect(status().isConflict())
                .andExpect(jsonPath("$.error").value("that time is already taken"));
    }

    @Test
    void bookingLaterTodaySucceeds() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-15T11:00:00")
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.status").value("BOOKED"))
                .andExpect(jsonPath("$.doctorName").value("Dr Maya Okafor"));
    }

    @Test
    void bookingInThePastIsRejected() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-12T10:00:00")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value(Matchers.containsString("past")));
    }

    @Test
    void myAppointmentsComeEarliestFirstOnePageAtATime() throws Exception {
        String me = newPatient();
        book(me, OKAFOR, "2027-03-18T09:00:00").andExpect(status().isCreated());
        book(me, OKAFOR, "2027-03-16T11:00:00").andExpect(status().isCreated());
        book(me, OKAFOR, "2027-03-17T10:00:00").andExpect(status().isCreated());

        mvc.perform(get("/api/appointments/mine?page=1&size=2").header("Authorization", "Bearer " + me))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.page").value(1))
                .andExpect(jsonPath("$.total").value(3))
                .andExpect(jsonPath("$.items.length()").value(2))
                .andExpect(jsonPath("$.items[0].startsAt").value("2027-03-16T11:00:00"))
                .andExpect(jsonPath("$.items[1].startsAt").value("2027-03-17T10:00:00"));
    }

    private ResultActions book(String token, long doctorId, String startsAt) throws Exception {
        String body = "{\"doctorId\":" + doctorId + ",\"startsAt\":\"" + startsAt + "\",\"reason\":\"Check-up\"}";
        return mvc.perform(post("/api/appointments").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    /** Signs up a new patient and returns their token. */
    private String newPatient() throws Exception {
        String email = "p-" + UUID.randomUUID() + "@example.test";
        String account = "{\"email\":\"" + email + "\",\"password\":\"long-enough-1\",\"fullName\":\"Test Patient\"}";
        mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(account))
                .andExpect(status().isCreated());
        String login = "{\"email\":\"" + email + "\",\"password\":\"long-enough-1\"}";
        String response = mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON).content(login))
                .andExpect(status().isOk())
                .andReturn().getResponse().getContentAsString();
        return json.readTree(response).get("token").asText();
    }
}
