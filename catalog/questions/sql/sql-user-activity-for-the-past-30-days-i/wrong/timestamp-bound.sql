SELECT date(checked_in_at) AS checkin_day,
       COUNT(DISTINCT member_id) AS active_members
FROM studio_checkins
WHERE checked_in_at BETWEEN '2026-05-02' AND '2026-05-31'
GROUP BY date(checked_in_at)
ORDER BY checkin_day;
