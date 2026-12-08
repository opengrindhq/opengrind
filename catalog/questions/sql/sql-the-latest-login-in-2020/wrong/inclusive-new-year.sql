SELECT patron_id, MAX(logged_in_at) AS last_login
FROM terminal_logins
WHERE logged_in_at >= '2020-01-01' AND logged_in_at <= '2021-01-01 23:59:59'
GROUP BY patron_id
ORDER BY patron_id;
