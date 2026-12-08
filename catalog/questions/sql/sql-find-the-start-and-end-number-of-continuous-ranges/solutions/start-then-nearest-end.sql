SELECT s.log_id AS range_start,
       MIN(e.log_id) AS range_end
FROM (
  SELECT a.log_id
  FROM logged_ids a
  WHERE NOT EXISTS (SELECT 1 FROM logged_ids b WHERE b.log_id = a.log_id - 1)
) s
JOIN (
  SELECT a.log_id
  FROM logged_ids a
  WHERE NOT EXISTS (SELECT 1 FROM logged_ids b WHERE b.log_id = a.log_id + 1)
) e ON e.log_id >= s.log_id
GROUP BY s.log_id
ORDER BY s.log_id;
