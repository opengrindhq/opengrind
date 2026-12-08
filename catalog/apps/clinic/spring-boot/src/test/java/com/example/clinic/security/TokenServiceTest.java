package com.example.clinic.security;

import static org.assertj.core.api.Assertions.assertThat;

import java.math.BigDecimal;
import java.time.Clock;
import java.time.Duration;
import java.time.Instant;
import java.time.ZoneOffset;

import org.junit.jupiter.api.Test;

import com.example.clinic.config.ClinicProperties;
import com.example.clinic.model.Role;

class TokenServiceTest {

    private static final Instant NOW = Instant.parse("2027-03-15T13:00:00Z");

    private static TokenService at(Instant now) {
        ClinicProperties properties = new ClinicProperties("UTC", null,
                new ClinicProperties.Token("a-test-secret-of-some-length", Duration.ofHours(8)), null,
                BigDecimal.ZERO, null);
        return new TokenService(properties, Clock.fixed(now, ZoneOffset.UTC));
    }

    @Test
    void aTokenItIssuedIsValid() {
        TokenService tokens = at(NOW);
        String token = tokens.issue(42L, Role.DOCTOR).token();
        assertThat(tokens.verify(token)).contains(new ClinicPrincipal(42L, Role.DOCTOR));
    }

    @Test
    void anEditedTokenIsRejected() {
        TokenService tokens = at(NOW);
        String token = tokens.issue(42L, Role.PATIENT).token();
        String forged = java.util.Base64.getUrlEncoder().withoutPadding()
                .encodeToString("42:ADMIN:9999999999".getBytes()) + token.substring(token.indexOf('.'));
        assertThat(tokens.verify(forged)).isEmpty();
    }

    @Test
    void aTokenExpiresAfterItsLifetime() {
        String token = at(NOW).issue(7L, Role.PATIENT).token();
        assertThat(at(NOW.plus(Duration.ofHours(8)).minusSeconds(1)).verify(token)).isPresent();
        assertThat(at(NOW.plus(Duration.ofHours(8))).verify(token)).isEmpty();
    }

    @Test
    void garbageIsRejected() {
        TokenService tokens = at(NOW);
        assertThat(tokens.verify("")).isEmpty();
        assertThat(tokens.verify("no-dot-here")).isEmpty();
        assertThat(tokens.verify("abc.")).isEmpty();
    }
}
