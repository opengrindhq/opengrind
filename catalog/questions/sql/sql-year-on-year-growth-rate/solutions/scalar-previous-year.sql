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
       ROUND((SELECT (y.yearly_total - q.yearly_total) * 100.0 / q.yearly_total
              FROM yearly q
              WHERE q.item_name = y.item_name AND q.sales_year = y.sales_year - 1), 1) AS growth_percent
FROM yearly y
ORDER BY y.item_name, y.sales_year;
