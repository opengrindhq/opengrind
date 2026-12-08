WITH marked AS (
  SELECT hall_code, starts_at, ends_at, booking_id,
         LAG(ends_at) OVER (PARTITION BY hall_code ORDER BY starts_at, booking_id) AS prev_end
  FROM hall_bookings
),
flagged AS (
  SELECT hall_code, starts_at, ends_at, booking_id,
         CASE WHEN prev_end IS NULL OR starts_at >= prev_end THEN 1 ELSE 0 END AS is_new
  FROM marked
),
grouped AS (
  SELECT hall_code, starts_at, ends_at,
         SUM(is_new) OVER (PARTITION BY hall_code ORDER BY starts_at, booking_id ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS grp
  FROM flagged
)
SELECT hall_code, MIN(starts_at) AS merged_start, MAX(ends_at) AS merged_end
FROM grouped
GROUP BY hall_code, grp
ORDER BY hall_code, merged_start;
