SELECT patron_id, MAX(logged_in_at) AS last_login
FROM terminal_logins
WHERE strftime('%Y', logged_in_at) = '2020'
GROUP BY patron_id
ORDER BY patron_id;
