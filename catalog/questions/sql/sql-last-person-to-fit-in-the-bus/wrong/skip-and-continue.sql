WITH RECURSIVE walk(queue_no, rider_name, boards, aboard_kg) AS (
  SELECT 0, NULL, 0, 0
  UNION ALL
  SELECT b.queue_no,
         b.rider_name,
         w.aboard_kg + b.weight_kg <= 1000,
         CASE WHEN w.aboard_kg + b.weight_kg <= 1000 THEN w.aboard_kg + b.weight_kg ELSE w.aboard_kg END
  FROM walk w
  JOIN bus_queue b ON b.queue_no = (SELECT MIN(n.queue_no) FROM bus_queue n WHERE n.queue_no > w.queue_no)
)
SELECT rider_name, aboard_kg AS boarded_total_kg
FROM walk
WHERE boards
ORDER BY queue_no DESC
LIMIT 1;
