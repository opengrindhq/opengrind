SELECT rider_name
FROM riders
WHERE rider_id NOT IN (SELECT rider_id FROM rentals);
