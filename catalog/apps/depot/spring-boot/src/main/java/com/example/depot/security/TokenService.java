package com.example.depot.security;

import java.nio.charset.StandardCharsets;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.time.Clock;
import java.time.Duration;
import java.time.Instant;
import java.util.Base64;
import java.util.Optional;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

import org.springframework.stereotype.Service;

import com.example.depot.config.DepotProperties;
import com.example.depot.model.Role;

/**
 * Issues and checks bearer tokens. A token is {@code <payload>.<signature>}: the payload is
 * {@code userId:role:expiresAtEpochSecond} in URL-safe Base64, the signature an HMAC-SHA256 of
 * the encoded payload with the server's secret.
 */
@Service
public class TokenService {

    private static final String ALGORITHM = "HmacSHA256";
    private static final Base64.Encoder ENCODER = Base64.getUrlEncoder().withoutPadding();
    private static final Base64.Decoder DECODER = Base64.getUrlDecoder();

    private final byte[] secret;
    private final Duration ttl;
    private final Clock clock;

    public TokenService(DepotProperties properties, Clock clock) {
        String configured = properties.token() == null ? null : properties.token().secret();
        if (configured == null || configured.length() < 16) {
            throw new IllegalStateException("depot.token.secret must be at least 16 characters");
        }
        this.secret = configured.getBytes(StandardCharsets.UTF_8);
        this.ttl = properties.token().ttl() == null ? Duration.ofHours(8) : properties.token().ttl();
        this.clock = clock;
    }

    public record IssuedToken(String token, Instant expiresAt) {
    }

    public IssuedToken issue(Long userId, Role role) {
        Instant expiresAt = clock.instant().plus(ttl);
        String payload = userId + ":" + role.name() + ":" + expiresAt.getEpochSecond();
        String encoded = ENCODER.encodeToString(payload.getBytes(StandardCharsets.UTF_8));
        return new IssuedToken(encoded + "." + sign(encoded), expiresAt);
    }

    /** The token's owner, or empty for a token that is malformed, forged or expired. */
    public Optional<DepotPrincipal> verify(String token) {
        if (token == null) {
            return Optional.empty();
        }
        int dot = token.indexOf('.');
        if (dot <= 0 || dot == token.length() - 1) {
            return Optional.empty();
        }
        String encoded = token.substring(0, dot);
        byte[] signature = token.substring(dot + 1).getBytes(StandardCharsets.UTF_8);
        if (!MessageDigest.isEqual(sign(encoded).getBytes(StandardCharsets.UTF_8), signature)) {
            return Optional.empty();
        }
        try {
            String[] parts = new String(DECODER.decode(encoded), StandardCharsets.UTF_8).split(":");
            if (parts.length != 3) {
                return Optional.empty();
            }
            Instant expiresAt = Instant.ofEpochSecond(Long.parseLong(parts[2]));
            if (!clock.instant().isBefore(expiresAt)) {
                return Optional.empty();
            }
            return Optional.of(new DepotPrincipal(Long.parseLong(parts[0]), Role.valueOf(parts[1])));
        } catch (IllegalArgumentException e) {
            return Optional.empty();
        }
    }

    private String sign(String encodedPayload) {
        try {
            Mac mac = Mac.getInstance(ALGORITHM);
            mac.init(new SecretKeySpec(secret, ALGORITHM));
            return ENCODER.encodeToString(mac.doFinal(encodedPayload.getBytes(StandardCharsets.UTF_8)));
        } catch (GeneralSecurityException e) {
            throw new IllegalStateException("cannot sign tokens", e);
        }
    }
}
