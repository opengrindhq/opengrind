SELECT s.baker AS baker,
       COUNT(DISTINCT CASE WHEN o.shift_id IS NOT NULL THEN s.shift_id END) AS overlapping_shifts
FROM bakery_shifts s
LEFT JOIN bakery_shifts o
  ON o.baker = s.baker
 AND o.shift_id <> s.shift_id
 AND o.starts_at < s.ends_at
 AND s.starts_at < o.ends_at
GROUP BY s.baker
ORDER BY s.baker;
