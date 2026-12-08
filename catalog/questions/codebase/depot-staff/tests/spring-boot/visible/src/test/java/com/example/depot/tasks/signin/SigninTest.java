package com.example.depot.tasks.signin;

import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.get;
import static org.springframework.test.web.servlet.request.MockMvcRequestBuilders.post;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.jsonPath;
import static org.springframework.test.web.servlet.result.MockMvcResultMatchers.status;

import java.nio.charset.StandardCharsets;
import java.time.Instant;
import java.util.Base64;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

import org.junit.jupiter.api.Test;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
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
 * Signing up, signing in and staff accounts over HTTP, against the seed data in the README. Every password there is
 * the role's: customer-pass-1, picker-pass-1, manager-pass-1, admin-pass-1. June Park (user 5) is a customer. The
 * clock is fixed at Monday 15 March 2027, 09:00 UTC. The last tests here cover POST /api/admin/users.
 */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class SigninTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Value("${depot.token.secret}")
    String secret;

    @Test
    void aLoginLastsEightHours() throws Exception {
        loginAs("june.park@mail.test", "customer-pass-1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.expiresAt").value("2027-03-15T17:00:00Z"));
    }

    @Test
    void aRequestWithoutATokenMustSignIn() throws Exception {
        getAs(null, "/api/me")
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.error").value("authentication required"));
    }

    @Test
    void aCustomerWhoSignsUpWithCapitalsCanSignIn() throws Exception {
        register(account("Kim.Lowe@Mail.test", "kettle-and-tea", "Kim Lowe", null)).andExpect(status().isCreated());
        loginAs("Kim.Lowe@Mail.test", "kettle-and-tea").andExpect(status().isOk());
    }

    @Test
    void aSignedInCustomerReadsTheirProfile() throws Exception {
        getAs(login("june.park@mail.test", "customer-pass-1"), "/api/me")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.userId").value(5))
                .andExpect(jsonPath("$.fullName").value("June Park"))
                .andExpect(jsonPath("$.role").value("CUSTOMER"));
    }

    @Test
    void aWrongPasswordIsRefused() throws Exception {
        loginAs("june.park@mail.test", "not-her-password")
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.error").value("invalid email or password"));
    }

    @Test
    void aCustomerCannotOpenTheReports() throws Exception {
        getAs(login("june.park@mail.test", "customer-pass-1"), "/api/reports/low-stock")
                .andExpect(status().isForbidden());
    }

    @Test
    void anAdminAddsAPicker() throws Exception {
        postAs(admin(), "/api/admin/users", account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.email").value("ravi.shah@depot.test"))
                .andExpect(jsonPath("$.fullName").value("Ravi Shah"))
                .andExpect(jsonPath("$.role").value("PICKER"));
    }

    @Test
    void aNewPickerCanSignIn() throws Exception {
        postAs(admin(), "/api/admin/users", account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
                .andExpect(status().isCreated());
        loginAs("ravi.shah@depot.test", "picker-pass-2")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.role").value("PICKER"));
    }

    @Test
    void aCustomerAccountCannotBeMadeHere() throws Exception {
        postAs(admin(), "/api/admin/users", account("ravi.shah@mail.test", "customer-pass-2", "Ravi Shah", "CUSTOMER"))
                .andExpect(status().isBadRequest());
    }

    @Test
    void aStaffEmailAlreadyTakenIsAConflict() throws Exception {
        postAs(admin(), "/api/admin/users", account("june.park@mail.test", "picker-pass-2", "June Park", "PICKER"))
                .andExpect(status().isConflict());
    }

    @Test
    void aManagerCannotAddStaff() throws Exception {
        postAs(login("owen.price@depot.test", "manager-pass-1"), "/api/admin/users",
                account("ravi.shah@depot.test", "picker-pass-2", "Ravi Shah", "PICKER"))
                .andExpect(status().isForbidden());
    }

    @Test
    void aStaffPasswordNeedsEightCharacters() throws Exception {
        postAs(admin(), "/api/admin/users", account("ravi.shah@depot.test", "short", "Ravi Shah", "PICKER"))
                .andExpect(status().isBadRequest());
    }

    /** A body for POST /api/auth/register, or with a role for POST /api/admin/users. */
    private static String account(String email, String password, String fullName, String role) {
        return "{\"email\": \"" + email + "\", \"password\": \"" + password + "\", \"fullName\": \"" + fullName + "\""
                + (role == null ? "" : ", \"role\": \"" + role + "\"") + "}";
    }

    /** A token signed with the app's own secret, in the format TokenService describes. */
    private String tokenFor(long userId, String role, String expiresAt) throws Exception {
        Base64.Encoder encoder = Base64.getUrlEncoder().withoutPadding();
        String payload = userId + ":" + role + ":" + Instant.parse(expiresAt).getEpochSecond();
        String encoded = encoder.encodeToString(payload.getBytes(StandardCharsets.UTF_8));
        Mac mac = Mac.getInstance("HmacSHA256");
        mac.init(new SecretKeySpec(secret.getBytes(StandardCharsets.UTF_8), "HmacSHA256"));
        return encoded + "." + encoder.encodeToString(mac.doFinal(encoded.getBytes(StandardCharsets.UTF_8)));
    }

    private ResultActions loginAs(String email, String password) throws Exception {
        return mvc.perform(post("/api/auth/login").contentType(MediaType.APPLICATION_JSON)
                .content("{\"email\": \"" + email + "\", \"password\": \"" + password + "\"}"));
    }

    private String login(String email, String password) throws Exception {
        return read(loginAs(email, password).andExpect(status().isOk())).get("token").asText();
    }

    private ResultActions register(String body) throws Exception {
        return mvc.perform(post("/api/auth/register").contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions postAs(String token, String path, String body) throws Exception {
        var request = post(path).header("Authorization", "Bearer " + token);
        return mvc.perform(body == null ? request : request.contentType(MediaType.APPLICATION_JSON).content(body));
    }

    private ResultActions getAs(String token, String path) throws Exception {
        var request = get(path);
        return mvc.perform(token == null ? request : request.header("Authorization", "Bearer " + token));
    }

    private JsonNode read(ResultActions done) throws Exception {
        return json.readTree(done.andReturn().getResponse().getContentAsString());
    }

    private String admin() throws Exception {
        return login("admin@depot.test", "admin-pass-1");
    }
}
