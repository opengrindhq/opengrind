WITH cutoff AS (
  SELECT MAX(checked_in_at) AS newest FROM gym_checkins
),
earlier AS (
  SELECT member_id, MAX(checked_in_at) AS picked_at
  FROM gym_checkins, cutoff
  WHERE checked_in_at < newest
  GROUP BY member_id
)
SELECT e.member_id, c.checked_in_at, c.zone
FROM earlier e
JOIN gym_checkins c ON c.member_id = e.member_id AND c.checked_in_at = e.picked_at
ORDER BY e.member_id;
