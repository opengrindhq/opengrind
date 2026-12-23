SELECT ROUND(
  CAST(COUNT(DISTINCT n.member_id) AS REAL)
  / COUNT(DISTINCT c.member_id), 2) AS next_day_share
FROM choir_checkins c
LEFT JOIN choir_checkins n
  ON n.member_id = c.member_id
 AND n.checkin_on = date(c.checkin_on, '+1 day');
