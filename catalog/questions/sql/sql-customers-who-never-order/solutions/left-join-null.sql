SELECT r.rider_name
FROM riders r
LEFT JOIN rentals t ON t.rider_id = r.rider_id
WHERE t.rental_id IS NULL;
