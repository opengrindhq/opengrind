SELECT b.name AS baker_name,
       COALESCE(x.worked_minutes, 0) AS worked_minutes
FROM bakers b
LEFT JOIN (
  SELECT baker_id,
         (SUM(CAST(strftime('%s', clocked_out) AS INTEGER)
              - CAST(strftime('%s', clocked_in) AS INTEGER)) + 59) / 60 AS worked_minutes
  FROM shift_punches
  GROUP BY baker_id
) x ON x.baker_id = b.baker_id
WHERE COALESCE(x.worked_minutes, 0) < b.required_hours * 60;
