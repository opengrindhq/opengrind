SELECT ROUND(
  1.0 * SUM(CASE WHEN EXISTS (
        SELECT 1 FROM choir_checkins c
        WHERE c.member_id = f.member_id
          AND c.checkin_on = date(f.first_day, '+1 day'))
      THEN 1 ELSE 0 END)
  / COUNT(*), 2) AS next_day_share
FROM (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
) f;
