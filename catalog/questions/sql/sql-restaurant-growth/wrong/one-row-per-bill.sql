SELECT run.served_day AS served_day,
       ROUND(run.total, 2) AS seven_day_total,
       ROUND(run.total / 7.0, 2) AS seven_day_average
FROM (
  SELECT b.served_on AS served_day,
         (SELECT SUM(w.amount_paid)
          FROM bistro_bills w
          WHERE w.served_on BETWEEN date(b.served_on, '-6 day') AND b.served_on) AS total
  FROM bistro_bills b
  WHERE b.served_on >= date((SELECT MIN(served_on) FROM bistro_bills), '+6 day')
) run
ORDER BY run.served_day;
