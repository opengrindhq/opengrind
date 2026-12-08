SELECT DISTINCT c.film_title
FROM film_catalog c
WHERE c.family_flag = 'Y'
  AND EXISTS (
    SELECT 1
    FROM play_log p
    WHERE p.film_id = c.film_id
      AND p.played_at >= '2026-03-01'
      AND p.played_at < '2026-04-01'
  );
