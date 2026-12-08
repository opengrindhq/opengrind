SELECT DISTINCT h1.buyer AS buyer
FROM bakery_sales h1
WHERE h1.sold_on BETWEEN '2026-01-01' AND '2026-06-30'
  AND NOT EXISTS (
    SELECT 1
    FROM bakery_sales h2
    WHERE h2.buyer = h1.buyer
      AND h2.sold_on BETWEEN '2026-07-01' AND '2026-12-31'
  );
