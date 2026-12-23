WITH boarding AS (
  SELECT rider_name,
         queue_no,
         SUM(weight_kg) OVER (
           ORDER BY queue_no ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS boarded_total_kg
  FROM bus_queue
)
SELECT rider_name, boarded_total_kg
FROM boarding
WHERE queue_no < (SELECT MIN(queue_no) FROM boarding WHERE boarded_total_kg > 1000)
ORDER BY queue_no DESC
LIMIT 1;
