WITH counts AS (
  SELECT sender_name AS member, COUNT(*) AS swap_count
  FROM seed_swaps
  GROUP BY sender_name
)
SELECT member, swap_count
FROM counts
WHERE swap_count = (SELECT MAX(swap_count) FROM counts);
