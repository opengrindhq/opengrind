SELECT DISTINCT a.rider AS rider
FROM ferry_tickets AS a
JOIN ferry_tickets AS b
  ON b.rider = a.rider
 AND b.ticket_id <> a.ticket_id
 AND ABS(julianday(b.bought_on) - julianday(a.bought_on)) <= 7;
