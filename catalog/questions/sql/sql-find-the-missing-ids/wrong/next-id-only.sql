SELECT t.ticket_no + 1 AS missing_no
FROM ferry_tickets t
WHERE t.ticket_no + 1 NOT IN (SELECT ticket_no FROM ferry_tickets)
  AND t.ticket_no < (SELECT MAX(ticket_no) FROM ferry_tickets)
ORDER BY missing_no;
