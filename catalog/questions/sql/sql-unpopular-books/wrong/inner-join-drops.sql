SELECT t.title, SUM(s.copies) AS copies_sold
FROM press_titles t
JOIN copy_sales s ON s.title_id = t.title_id
WHERE s.sold_on BETWEEN '2025-07-01' AND '2026-06-30'
  AND t.first_on <= '2026-05-30'
GROUP BY t.title_id, t.title
HAVING SUM(s.copies) < 10
ORDER BY copies_sold, t.title;
