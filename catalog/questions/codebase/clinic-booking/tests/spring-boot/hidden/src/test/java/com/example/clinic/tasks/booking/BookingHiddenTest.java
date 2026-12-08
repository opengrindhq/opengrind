package com.example.clinic.tasks.booking;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.util.UUID;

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

@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class BookingHiddenTest {

    static final long OKAFOR = 1;

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Test
    void bookingTheSlotRightBeforeAnotherSucceeds() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:30:00").andExpect(status().isCreated());
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
    }

    @Test
    void reschedulingNextToAnotherBookingSucceeds() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
        String me = newPatient();
        long id = id(book(me, OKAFOR, "2027-03-16T11:30:00").andExpect(status().isCreated()));
        reschedule(me, id, "2027-03-16T10:30:00")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.startsAt").value("2027-03-16T10:30:00"));
    }

    @Test
    void reschedulingToLaterTodaySucceeds() throws Exception {
        String me = newPatient();
        long id = id(book(me, OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated()));
        reschedule(me, id, "2027-03-15T11:30:00")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.startsAt").value("2027-03-15T11:30:00"));
    }

    @Test
    void cancellingExactlyADayAheadIsNotLate() throws Exception {
        String me = newPatient();
        long id = id(book(me, OKAFOR, "2027-03-16T09:00:00").andExpect(status().isCreated()));
        mvc.perform(post("/api/appointments/" + id + "/cancel").header("Authorization", "Bearer " + me))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.status").value("CANCELLED"))
                .andExpect(jsonPath("$.lateCancellation").value(false));
    }

    @Test
    void theSecondPageHoldsTheRest() throws Exception {
        String me = newPatient();
        book(me, OKAFOR, "2027-03-18T09:00:00").andExpect(status().isCreated());
        book(me, OKAFOR, "2027-03-16T11:00:00").andExpect(status().isCreated());
        book(me, OKAFOR, "2027-03-17T10:00:00").andExpect(status().isCreated());
        mvc.perform(get("/api/appointments/mine?page=2&size=2").header("Authorization", "Bearer " + me))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.page").value(2))
                .andExpect(jsonPath("$.items.length()").value(1))
                .andExpect(jsonPath("$.items[0].startsAt").value("2027-03-18T09:00:00"));
    }

    @Test
    void aCancelledBookingFreesItsSlot() throws Exception {
        String first = newPatient();
        long id = id(book(first, OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated()));
        mvc.perform(post("/api/appointments/" + id + "/cancel").header("Authorization", "Bearer " + first))
                .andExpect(status().isOk());
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
    }

    @Test
    void aTimeBetweenSlotsIsRejected() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:10:00")
                .andExpect(status().isBadRequest())
                .andExpect(jsonPath("$.error").value("startsAt: not one of the doctor's slots"));
    }

    @Test
    void freeSlotsLeaveOutTheBookedOne() throws Exception {
        book(newPatient(), OKAFOR, "2027-03-16T10:00:00").andExpect(status().isCreated());
        mvc.perform(get("/api/doctors/1/slots?date=2027-03-16"))
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.slots.length()").value(5))
                .andExpect(jsonPath("$.slots[1].startsAt").value("2027-03-16T09:30:00"))
                .andExpect(jsonPath("$.slots[2].startsAt").value("2027-03-16T10:30:00"));
    }

    @Test
    void aPageOfMoreThanFiftyIsRejected() throws Exception {
        mvc.perform(get("/api/appointments/mine?page=1&size=51").header("Authorization", "Bearer " + newPatient()))
                .andExpect(status().isBadRequest());
    }

    private ResultActions book(String token, long doctorId, String startsAt) throws Exception {
        String body = "{\"doctorId\":" + doctorId + ",\"startsAt\":\"" + startsAt + "\"}";
        return mvc.perform(post("/api/appointments").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions reschedule(String token, long id, String startsAt) throws Exception {
        return mvc.perform(post("/api/appointments/" + id + "/reschedule").header("Authorization", "Bearer " + token)
                .contentType(MediaType.APPLICATION_JSON).content("{\"startsAt\":\"" + startsAt + "\"}"));
    }

    private long id(ResultActions result) throws Exception {
        return json.readTree(result.andReturn().getResponse().getContentAsString()).get("id").asLong();
    }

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
