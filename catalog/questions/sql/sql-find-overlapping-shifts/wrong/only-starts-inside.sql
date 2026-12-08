WITH flagged AS (
  SELECT s.baker AS baker,
         s.shift_id AS shift_id,
         EXISTS (
           SELECT 1 FROM bakery_shifts o
           WHERE o.baker = s.baker
             AND o.shift_id <> s.shift_id
             AND o.starts_at >= s.starts_at
             AND o.starts_at < s.ends_at
         ) AS is_clash
  FROM bakery_shifts s
)
SELECT baker, SUM(is_clash) AS overlapping_shifts
FROM flagged
GROUP BY baker
ORDER BY baker;
