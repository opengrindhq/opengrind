WITH per_shift AS (
  SELECT baker_id,
         (CAST(strftime('%s', clocked_out) AS INTEGER)
          - CAST(strftime('%s', clocked_in) AS INTEGER) + 59) / 60 AS minutes
  FROM shift_punches
)
SELECT b.name AS baker_name,
       COALESCE(SUM(s.minutes), 0) AS worked_minutes
FROM bakers b
LEFT JOIN per_shift s ON s.baker_id = b.baker_id
GROUP BY b.name
HAVING COALESCE(SUM(s.minutes), 0) < MAX(b.required_hours) * 60;
