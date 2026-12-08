WITH ranked AS (
  SELECT member_id, checked_in_at, zone,
         ROW_NUMBER() OVER (PARTITION BY member_id ORDER BY checked_in_at DESC) AS place,
         COUNT(*) OVER (PARTITION BY member_id) AS checkins
  FROM gym_checkins
)
SELECT member_id, checked_in_at, zone
FROM ranked
WHERE (place = 2 AND checkins > 2) OR (checkins = 1 AND place = 1)
ORDER BY member_id;
