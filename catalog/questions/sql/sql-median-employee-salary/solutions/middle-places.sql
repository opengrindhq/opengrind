WITH ranked AS (
  SELECT shop,
         tech_id,
         monthly_pay,
         ROW_NUMBER() OVER (PARTITION BY shop ORDER BY monthly_pay, tech_id) AS place,
         COUNT(*) OVER (PARTITION BY shop) AS headcount
  FROM technicians
)
SELECT shop, tech_id, monthly_pay
FROM ranked
WHERE place IN ((headcount + 1) / 2, (headcount + 2) / 2)
ORDER BY shop, monthly_pay, tech_id;
