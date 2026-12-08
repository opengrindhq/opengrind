SELECT product_name,
       CAST(strftime('%Y', from_day) AS INTEGER) AS sale_year,
       ROUND(SUM((julianday(to_day) - julianday(from_day) + 1) * daily_price), 2) AS total_amount
FROM day_rate_sales
GROUP BY product_name, sale_year
ORDER BY product_name, sale_year;
