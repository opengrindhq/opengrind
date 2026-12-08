SELECT visit.served_day AS served_day,
       ROUND(visit.total, 2) AS seven_day_total,
       ROUND(visit.total / 7.0, 2) AS seven_day_average
FROM (
  SELECT d.served_day AS served_day,
         (SELECT SUM(b.amount_paid)
          FROM bistro_bills b
          WHERE b.served_on BETWEEN date(d.served_day, '-6 day') AND d.served_day) AS total
  FROM (SELECT DISTINCT served_on AS served_day FROM bistro_bills) d
  WHERE d.served_day >= date((SELECT MIN(served_on) FROM bistro_bills), '+6 day')
) visit
ORDER BY visit.served_day;
