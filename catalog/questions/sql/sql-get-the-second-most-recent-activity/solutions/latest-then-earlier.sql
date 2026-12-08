WITH latest AS (
  SELECT member_id, MAX(checked_in_at) AS last_at
  FROM gym_checkins
  GROUP BY member_id
),
earlier AS (
  SELECT g.member_id, MAX(g.checked_in_at) AS prior_at
  FROM gym_checkins g
  JOIN latest l ON l.member_id = g.member_id
  WHERE g.checked_in_at < l.last_at
  GROUP BY g.member_id
),
pick AS (
  SELECT l.member_id, COALESCE(e.prior_at, l.last_at) AS picked_at
  FROM latest l
  LEFT JOIN earlier e ON e.member_id = l.member_id
)
SELECT p.member_id, c.checked_in_at, c.zone
FROM pick p
JOIN gym_checkins c ON c.member_id = p.member_id AND c.checked_in_at = p.picked_at
ORDER BY p.member_id;
