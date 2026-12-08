SELECT rider_name, weight_kg AS boarded_total_kg
FROM bus_queue
WHERE weight_kg <= 1000
ORDER BY queue_no DESC
LIMIT 1;
