WITH RECURSIVE seq(n) AS (
  SELECT MIN(ticket_no) FROM ferry_tickets
  UNION ALL
  SELECT n + 1 FROM seq WHERE n < (SELECT MAX(ticket_no) FROM ferry_tickets)
)
SELECT n AS missing_no
FROM seq
WHERE n NOT IN (SELECT ticket_no FROM ferry_tickets)
ORDER BY n;
