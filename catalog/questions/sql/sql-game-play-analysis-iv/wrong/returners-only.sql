SELECT ROUND(CAST(COUNT(DISTINCT c.member_id) AS REAL) / COUNT(DISTINCT f.member_id), 2) AS next_day_share
FROM (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
) f
JOIN choir_checkins c
  ON c.member_id = f.member_id
 AND c.checkin_on = date(f.first_day, '+1 day');
