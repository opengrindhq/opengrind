SELECT film_id, title, rating
FROM film_catalog
WHERE film_id % 2 = 1
  AND (blurb IS NULL OR blurb <> 'boring')
ORDER BY rating DESC, film_id DESC;
