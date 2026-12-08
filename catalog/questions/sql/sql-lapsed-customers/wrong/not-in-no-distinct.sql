SELECT s.buyer
FROM bakery_sales s
WHERE s.sold_on BETWEEN '2026-01-01' AND '2026-06-30'
  AND s.buyer NOT IN (
    SELECT t.buyer
    FROM bakery_sales t
    WHERE t.sold_on BETWEEN '2026-07-01' AND '2026-12-31'
  );
