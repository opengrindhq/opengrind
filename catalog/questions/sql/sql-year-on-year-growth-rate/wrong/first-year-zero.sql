WITH yearly AS (
  SELECT item_name,
         CAST(strftime('%Y', bought_on) AS INTEGER) AS sales_year,
         SUM(pounds_spent) AS yearly_total
  FROM canteen_purchases
  GROUP BY item_name, CAST(strftime('%Y', bought_on) AS INTEGER)
)
SELECT y.item_name,
       y.sales_year,
       ROUND(y.yearly_total, 2) AS yearly_spend,
       COALESCE(ROUND((y.yearly_total - p.yearly_total) * 100.0 / p.yearly_total, 1), 0) AS growth_percent
FROM yearly y
LEFT JOIN yearly p
  ON p.item_name = y.item_name AND p.sales_year = y.sales_year - 1
ORDER BY y.item_name, y.sales_year;
