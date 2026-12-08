WITH RECURSIVE years(y) AS (
  SELECT CAST(strftime('%Y', MIN(from_day)) AS INTEGER) FROM day_rate_sales
  UNION ALL
  SELECT y + 1 FROM years
  WHERE y < (SELECT CAST(strftime('%Y', MAX(to_day)) AS INTEGER) FROM day_rate_sales)
),
pieces AS (
  SELECT s.product_name,
         y.y AS sale_year,
         julianday(min(s.to_day, date(y.y || '-01-01', '+365 day', '-1 day')))
           - julianday(max(s.from_day, y.y || '-01-01')) + 1 AS days,
         s.daily_price
  FROM day_rate_sales s
  JOIN years y
    ON y.y BETWEEN CAST(strftime('%Y', s.from_day) AS INTEGER)
               AND CAST(strftime('%Y', s.to_day) AS INTEGER)
)
SELECT product_name, sale_year, ROUND(SUM(days * daily_price), 2) AS total_amount
FROM pieces
GROUP BY product_name, sale_year
ORDER BY product_name, sale_year;
