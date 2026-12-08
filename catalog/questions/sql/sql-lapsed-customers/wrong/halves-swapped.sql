SELECT DISTINCT buyer
FROM bakery_sales
WHERE sold_on BETWEEN '2026-07-01' AND '2026-12-31'
  AND buyer NOT IN (
    SELECT buyer
    FROM bakery_sales
    WHERE sold_on BETWEEN '2026-01-01' AND '2026-06-30'
  );
