WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
)
SELECT COALESCE(ROUND(1.0 * (SELECT COUNT(*) FROM answered) / NULLIF((SELECT COUNT(*) FROM asked), 0), 2), 0.0) AS accept_rate;
