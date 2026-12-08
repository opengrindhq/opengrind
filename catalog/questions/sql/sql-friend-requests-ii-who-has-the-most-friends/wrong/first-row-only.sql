WITH appearances AS (
  SELECT sender_name AS member FROM seed_swaps
  UNION ALL
  SELECT receiver_name FROM seed_swaps
),
counts AS (
  SELECT member, COUNT(*) AS swap_count
  FROM appearances
  GROUP BY member
)
SELECT member, swap_count
FROM counts
ORDER BY swap_count DESC
LIMIT 1;
