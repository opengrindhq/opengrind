SELECT DISTINCT c.film_title
FROM film_catalog c
JOIN play_log p ON p.film_id = c.film_id
WHERE c.family_flag LIKE 'Y'
  AND p.played_at >= '2026-03-01'
  AND p.played_at < '2026-04-01';
