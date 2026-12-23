WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
)
SELECT COALESCE(ROUND(AVG(CASE WHEN EXISTS (
         SELECT 1 FROM buddy_acceptances t
         WHERE (t.sender_id = asked.sender_id AND t.receiver_id = asked.receiver_id)
            OR (t.sender_id = asked.receiver_id AND t.receiver_id = asked.sender_id)
       ) THEN 1.0 ELSE 0.0 END), 2), 0.0) AS accept_rate
FROM asked;
