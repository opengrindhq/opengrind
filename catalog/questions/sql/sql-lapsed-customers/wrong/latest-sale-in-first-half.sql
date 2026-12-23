SELECT buyer
FROM bakery_sales
GROUP BY buyer
HAVING MAX(sold_on) BETWEEN '2026-01-01' AND '2026-06-30';
