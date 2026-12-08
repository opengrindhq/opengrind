WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
),
counts AS (
  SELECT (SELECT COUNT(*) FROM asked) AS n_asked,
         (SELECT COUNT(*)
          FROM asked a
          JOIN answered t ON t.sender_id = a.sender_id AND t.receiver_id = a.receiver_id) AS n_accepted
)
SELECT ROUND(CASE WHEN n_asked = 0 THEN 0.0 ELSE 1.0 * n_accepted / n_asked END, 2) AS accept_rate
FROM counts;
