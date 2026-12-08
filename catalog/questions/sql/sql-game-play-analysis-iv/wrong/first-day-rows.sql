SELECT ROUND(CAST(SUM(CASE WHEN EXISTS (
         SELECT 1 FROM choir_checkins n
         WHERE n.member_id = c.member_id
           AND n.checkin_on = date(c.checkin_on, '+1 day'))
       THEN 1 ELSE 0 END) AS REAL) / COUNT(*), 2) AS next_day_share
FROM choir_checkins c
WHERE c.checkin_on = (
  SELECT MIN(x.checkin_on) FROM choir_checkins x WHERE x.member_id = c.member_id
);
