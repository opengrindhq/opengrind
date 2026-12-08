SELECT t.title AS title,
       COALESCE(SUM(s.copies), 0) AS copies_sold
FROM press_titles t
LEFT JOIN copy_sales s
  ON s.title_id = t.title_id
 AND s.sold_on BETWEEN '2025-07-01' AND '2026-06-30'
WHERE t.first_on <= '2026-05-30'
GROUP BY t.title_id, t.title
HAVING COALESCE(SUM(s.copies), 0) <= 10
ORDER BY copies_sold, title;
