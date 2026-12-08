WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
),
matched AS (
  SELECT a.sender_id
  FROM asked a
  JOIN answered t ON t.sender_id = a.sender_id AND t.receiver_id = a.receiver_id
)
SELECT ROUND(1.0 * (SELECT COUNT(*) FROM matched) / (SELECT COUNT(*) FROM asked), 2) AS accept_rate;
