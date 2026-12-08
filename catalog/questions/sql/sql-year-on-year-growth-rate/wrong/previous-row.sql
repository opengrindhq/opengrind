WITH yearly AS (
  SELECT item_name,
         CAST(strftime('%Y', bought_on) AS INTEGER) AS sales_year,
         SUM(pounds_spent) AS yearly_total
  FROM canteen_purchases
  GROUP BY item_name, CAST(strftime('%Y', bought_on) AS INTEGER)
)
SELECT item_name,
       sales_year,
       ROUND(yearly_total, 2) AS yearly_spend,
       ROUND((yearly_total - LAG(yearly_total) OVER (PARTITION BY item_name ORDER BY sales_year)) * 100.0
             / LAG(yearly_total) OVER (PARTITION BY item_name ORDER BY sales_year), 1) AS growth_percent
FROM yearly
ORDER BY item_name, sales_year;
