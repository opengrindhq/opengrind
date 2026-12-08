WITH target AS (
  SELECT member_id, revenue
  FROM club_yearly_spend
  WHERE spend_year = 2025
)
SELECT member_id
FROM target
WHERE revenue > 0
ORDER BY member_id;
