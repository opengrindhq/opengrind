SELECT x.name AS baker_name,
       x.worked AS worked_minutes
FROM (
  SELECT b.name AS name,
         b.required_hours AS required_hours,
         (SELECT COALESCE(SUM((CAST(strftime('%s', p.clocked_out) AS INTEGER)
                               - CAST(strftime('%s', p.clocked_in) AS INTEGER) + 59) / 60), 0)
          FROM shift_punches p
          WHERE p.baker_id = b.baker_id) AS worked
  FROM bakers b
) x
WHERE x.worked < x.required_hours * 60;
