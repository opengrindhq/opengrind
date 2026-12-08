WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
)
SELECT COALESCE(ROUND(AVG(CASE WHEN answered.sender_id IS NULL THEN 0.0 ELSE 1.0 END), 2), 0.0) AS accept_rate
FROM asked
LEFT JOIN answered
  ON answered.sender_id = asked.sender_id AND answered.receiver_id = asked.receiver_id;
