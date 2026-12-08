SELECT sold_on AS sale_day,
       ROUND(SUM(price), 2) AS revenue
FROM ferry_tickets
GROUP BY sold_on
ORDER BY sold_on;
