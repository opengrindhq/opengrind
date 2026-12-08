package com.example.depot.tasks.signin;

import static org.assertj.core.api.Assertions.assertThat;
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

/** More accounts and tokens, against the seed data in the README. */
@SpringBootTest
@AutoConfigureMockMvc
@ActiveProfiles("test")
@Transactional
class SigninHiddenTest {

    @Autowired
    MockMvc mvc;

    @Autowired
    ObjectMapper json;

    @Value("${depot.token.secret}")
    String secret;

    @Test
    void aStaffLoginLastsEightHoursToo() throws Exception {
        loginAs("lena.brandt@depot.test", "picker-pass-1")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.expiresAt").value("2027-03-15T17:00:00Z"));
    }

    @Test
    void aTokenThatRanOutMustSignInAgain() throws Exception {
        getAs(tokenFor(5, "CUSTOMER", "2027-03-15T08:00:00Z"), "/api/me")
                .andExpect(status().isUnauthorized())
                .andExpect(jsonPath("$.error").value("authentication required"));
    }

    @Test
    void aForgedTokenMustSignInAgain() throws Exception {
        String token = tokenFor(5, "CUSTOMER", "2027-03-15T12:00:00Z");
        String forged = token.substring(0, token.length() - 1) + (token.endsWith("A") ? "B" : "A");
        getAs(forged, "/api/me").andExpect(status().isUnauthorized());
    }

    @Test
    void aTokenForLaterTodayStillWorks() throws Exception {
        getAs(tokenFor(5, "CUSTOMER", "2027-03-15T10:00:00Z"), "/api/me")
                .andExpect(status().isOk())
                .andExpect(jsonPath("$.email").value("june.park@mail.test"));
    }

    @Test
    void aPickerCannotOpenTheAdminPages() throws Exception {
        postAs(login("lena.brandt@depot.test", "picker-pass-1"), "/api/admin/reservations/release", null)
                .andExpect(status().isForbidden());
    }

    @Test
    void anEmailTakenInOtherCapitalsIsRefused() throws Exception {
        register(account("JUNE.PARK@mail.test", "another-pass", "June Park", null)).andExpect(status().isConflict());
    }

    @Test
    void theSignUpProfileShowsTheEmailInLowerCase() throws Exception {
        register(account("Kim.Lowe@Mail.test", "kettle-and-tea", "Kim Lowe", null))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.email").value("kim.lowe@mail.test"));
    }

    @Test
    void theNewStaffProfileMatchesMe() throws Exception {
        JsonNode created = read(postAs(admin(), "/api/admin/users",
                account("ravi.shah@depot.test", "manager-pass-2", "Ravi Shah", "MANAGER")));
        JsonNode me = read(getAs(login("ravi.shah@depot.test", "manager-pass-2"), "/api/me").andExpect(status().isOk()));
        assertThat(created).isEqualTo(me);
    }

    @Test
    void anAdminCanAddAnotherAdmin() throws Exception {
        postAs(admin(), "/api/admin/users", account("noor.haddad@depot.test", "admin-pass-2", "Noor Haddad", "ADMIN"))
                .andExpect(status().isCreated())
                .andExpect(jsonPath("$.role").value("ADMIN"));
        postAs(login("noor.haddad@depot.test", "admin-pass-2"), "/api/admin/reservations/release", null)
                .andExpect(status().isOk());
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
