WITH per_shift AS (
  SELECT baker_id,
         (CAST(strftime('%s', clocked_out) AS INTEGER)
          - CAST(strftime('%s', clocked_in) AS INTEGER) + 59) / 60 AS minutes
  FROM shift_punches
),
totals AS (
  SELECT baker_id, SUM(minutes) AS worked_minutes
  FROM per_shift
  GROUP BY baker_id
)
SELECT b.name AS baker_name,
       t.worked_minutes AS worked_minutes
FROM bakers b
JOIN totals t ON t.baker_id = b.baker_id
WHERE t.worked_minutes < b.required_hours * 60;
