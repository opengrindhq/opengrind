WITH visits AS (
  SELECT DISTINCT date(checked_in_at) AS checkin_day, member_id
  FROM studio_checkins
  WHERE date(checked_in_at) BETWEEN date('2026-05-31', '-29 day') AND '2026-05-31'
)
SELECT checkin_day, COUNT(*) AS active_members
FROM visits
GROUP BY checkin_day
ORDER BY checkin_day;
