WITH firsts AS (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
),
returners AS (
  SELECT DISTINCT f.member_id
  FROM firsts f
  JOIN choir_checkins c
    ON c.member_id = f.member_id
   AND c.checkin_on = date(f.first_day, '+1 day')
)
SELECT ROUND(
  CAST((SELECT COUNT(*) FROM returners) AS REAL)
  / (SELECT COUNT(*) FROM firsts), 2) AS next_day_share;
