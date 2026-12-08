SELECT b.rider_name AS rider_name,
       (SELECT SUM(w.weight_kg)
        FROM bus_queue w
        WHERE w.queue_no <= b.queue_no) AS boarded_total_kg
FROM bus_queue b
WHERE (SELECT SUM(w.weight_kg)
       FROM bus_queue w
       WHERE w.queue_no <= b.queue_no) <= 1000
ORDER BY b.queue_no DESC
LIMIT 1;
