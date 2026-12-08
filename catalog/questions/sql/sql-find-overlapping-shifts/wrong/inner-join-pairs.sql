SELECT s.baker AS baker,
       COUNT(DISTINCT s.shift_id) AS overlapping_shifts
FROM bakery_shifts s
JOIN bakery_shifts o
  ON o.baker = s.baker
 AND o.shift_id <> s.shift_id
 AND o.starts_at < s.ends_at
 AND s.starts_at < o.ends_at
GROUP BY s.baker
ORDER BY s.baker;
