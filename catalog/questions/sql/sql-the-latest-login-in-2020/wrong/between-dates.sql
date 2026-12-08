SELECT patron_id, MAX(logged_in_at) AS last_login
FROM terminal_logins
WHERE logged_in_at BETWEEN '2020-01-01' AND '2020-12-31'
GROUP BY patron_id
ORDER BY patron_id;
