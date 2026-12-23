SELECT visit.served_day AS served_day,
       ROUND(visit.total, 2) AS seven_day_total,
       ROUND(visit.average, 2) AS seven_day_average
FROM (
  SELECT d.served_day AS served_day, SUM(t.total) AS total, AVG(t.total) AS average
  FROM (SELECT DISTINCT served_on AS served_day FROM bistro_bills) d
  JOIN (SELECT served_on, SUM(amount_paid) AS total FROM bistro_bills GROUP BY served_on) t
    ON t.served_on BETWEEN date(d.served_day, '-6 day') AND d.served_day
  WHERE d.served_day >= date((SELECT MIN(served_on) FROM bistro_bills), '+6 day')
  GROUP BY d.served_day
) visit
ORDER BY visit.served_day;
