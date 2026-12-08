SELECT DISTINCT a.rider AS rider
FROM ferry_tickets AS a
JOIN ferry_tickets AS b
  ON b.rider = a.rider
 AND a.bought_on < b.bought_on
 AND julianday(b.bought_on) - julianday(a.bought_on) <= 7;
