SELECT date(checked_in_at) AS checkin_day,
       COUNT(DISTINCT member_id) AS active_members
FROM studio_checkins
WHERE date(checked_in_at) BETWEEN date('2026-05-31', '-29 day') AND '2026-05-31'
GROUP BY date(checked_in_at)
ORDER BY checkin_day;
