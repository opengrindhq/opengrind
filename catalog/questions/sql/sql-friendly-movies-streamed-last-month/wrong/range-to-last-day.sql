SELECT DISTINCT c.film_title
FROM film_catalog c
JOIN play_log p ON p.film_id = c.film_id
WHERE c.family_flag = 'Y'
  AND p.played_at BETWEEN '2026-03-01' AND '2026-03-31';
