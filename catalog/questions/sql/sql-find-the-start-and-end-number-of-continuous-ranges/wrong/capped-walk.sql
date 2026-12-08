WITH RECURSIVE walk(range_start, cur) AS (
  SELECT l.log_id, l.log_id
  FROM logged_ids l
  WHERE NOT EXISTS (SELECT 1 FROM logged_ids p WHERE p.log_id = l.log_id - 1)
  UNION ALL
  SELECT w.range_start, w.cur + 1
  FROM walk w
  WHERE w.cur - w.range_start < 4
    AND EXISTS (SELECT 1 FROM logged_ids n WHERE n.log_id = w.cur + 1)
)
SELECT range_start,
       MAX(cur) AS range_end
FROM walk
GROUP BY range_start
ORDER BY range_start;
