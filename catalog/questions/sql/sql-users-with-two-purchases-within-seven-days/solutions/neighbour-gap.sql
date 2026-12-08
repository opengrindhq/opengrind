WITH gaps AS (
  SELECT rider,
         julianday(bought_on) - julianday(LAG(bought_on) OVER (PARTITION BY rider ORDER BY bought_on, ticket_id)) AS gap_days
  FROM ferry_tickets
)
SELECT DISTINCT rider AS rider
FROM gaps
WHERE gap_days <= 7;
