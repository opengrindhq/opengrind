WITH ranked AS (
  SELECT shop,
         monthly_pay,
         ROW_NUMBER() OVER (PARTITION BY shop ORDER BY monthly_pay, tech_id) AS place,
         COUNT(*) OVER (PARTITION BY shop) AS headcount
  FROM technicians
),
middle_pay AS (
  SELECT shop, monthly_pay
  FROM ranked
  WHERE place IN ((headcount + 1) / 2, (headcount + 2) / 2)
)
SELECT t.shop, t.tech_id, t.monthly_pay
FROM technicians AS t
JOIN middle_pay AS m ON m.shop = t.shop AND m.monthly_pay = t.monthly_pay
ORDER BY t.shop, t.monthly_pay, t.tech_id;
