WITH firsts AS (
  SELECT member_id, MIN(checkin_on) AS first_day
  FROM choir_checkins
  GROUP BY member_id
)
SELECT ROUND(CAST(COUNT(*) AS REAL) / (SELECT COUNT(*) FROM firsts), 2) AS next_day_share
FROM firsts f
WHERE EXISTS (
  SELECT 1 FROM choir_checkins c
  WHERE c.member_id = f.member_id AND c.checkin_on > f.first_day
);
