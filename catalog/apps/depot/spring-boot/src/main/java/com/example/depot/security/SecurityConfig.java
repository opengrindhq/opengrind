package com.example.depot.security;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.http.HttpMethod;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configurers.AbstractHttpConfigurer;
import org.springframework.security.config.http.SessionCreationPolicy;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.web.authentication.UsernamePasswordAuthenticationFilter;

/**
 * Who may call what. The rules here are the coarse ones, by role and path, and the first that
 * matches decides; the services check ownership (a customer's own order or return).
 */
@Configuration
public class SecurityConfig {

    private static final String[] WAREHOUSE = {"PICKER", "MANAGER", "ADMIN"};
    private static final String[] MANAGERS = {"MANAGER", "ADMIN"};

    @Bean
    public SecurityFilterChain securityFilterChain(HttpSecurity http, TokenService tokenService,
            SecurityErrorHandlers errors) throws Exception {
        http
                .csrf(AbstractHttpConfigurer::disable)
                .httpBasic(AbstractHttpConfigurer::disable)
                .formLogin(AbstractHttpConfigurer::disable)
                .logout(AbstractHttpConfigurer::disable)
                .sessionManagement(session -> session.sessionCreationPolicy(SessionCreationPolicy.STATELESS))
                .exceptionHandling(handling -> handling
                        .authenticationEntryPoint(errors)
                        .accessDeniedHandler(errors))
                .authorizeHttpRequests(auth -> auth
                        .requestMatchers(HttpMethod.POST, "/api/auth/register", "/api/auth/login").permitAll()
                        .requestMatchers(HttpMethod.GET, "/api/categories", "/api/products", "/api/products/*")
                        .permitAll()
                        .requestMatchers("/api/admin/**").hasRole("ADMIN")
                        .requestMatchers("/api/reports/**").hasAnyRole(MANAGERS)
                        .requestMatchers(HttpMethod.POST, "/api/products").hasAnyRole(MANAGERS)
                        .requestMatchers(HttpMethod.PUT, "/api/products/*").hasAnyRole(MANAGERS)
                        .requestMatchers(HttpMethod.POST, "/api/stock/**").hasAnyRole(MANAGERS)
                        .requestMatchers("/api/stock/**", "/api/locations", "/api/picking/**").hasAnyRole(WAREHOUSE)
                        .requestMatchers(HttpMethod.GET, "/api/orders").hasAnyRole(WAREHOUSE)
                        .requestMatchers(HttpMethod.POST, "/api/orders").hasRole("CUSTOMER")
                        .requestMatchers(HttpMethod.POST, "/api/orders/*/pick", "/api/orders/*/ship")
                        .hasAnyRole(WAREHOUSE)
                        .requestMatchers(HttpMethod.POST, "/api/returns").hasRole("CUSTOMER")
                        .requestMatchers(HttpMethod.GET, "/api/returns").hasAnyRole(MANAGERS)
                        .requestMatchers(HttpMethod.POST, "/api/returns/**").hasAnyRole(MANAGERS)
                        .requestMatchers("/error").permitAll()
                        .anyRequest().authenticated())
                .addFilterBefore(new TokenAuthenticationFilter(tokenService),
                        UsernamePasswordAuthenticationFilter.class);
        return http.build();
    }

    /** Tests lower the cost (depot.password-strength) so that signing up takes milliseconds. */
    @Bean
    public PasswordEncoder passwordEncoder(@Value("${depot.password-strength:10}") int strength) {
        return new BCryptPasswordEncoder(strength);
    }
}
