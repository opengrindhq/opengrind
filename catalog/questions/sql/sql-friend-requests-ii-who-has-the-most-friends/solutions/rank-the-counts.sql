WITH appearances AS (
  SELECT sender_name AS member FROM seed_swaps
  UNION ALL
  SELECT receiver_name FROM seed_swaps
),
counts AS (
  SELECT member, COUNT(*) AS swap_count
  FROM appearances
  GROUP BY member
),
ranked AS (
  SELECT member, swap_count,
         RANK() OVER (ORDER BY swap_count DESC) AS place
  FROM counts
)
SELECT member, swap_count
FROM ranked
WHERE place = 1;
