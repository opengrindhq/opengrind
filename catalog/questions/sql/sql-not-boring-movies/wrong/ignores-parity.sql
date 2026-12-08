SELECT film_id, title, rating
FROM film_catalog
WHERE blurb IS NULL OR blurb <> 'boring'
ORDER BY rating DESC, film_id ASC;
