SELECT title, copies_sold
FROM (
  SELECT t.title AS title,
         (SELECT COALESCE(SUM(s.copies), 0)
          FROM copy_sales s
          WHERE s.title_id = t.title_id
            AND s.sold_on BETWEEN '2025-07-01' AND '2026-06-30') AS copies_sold
  FROM press_titles t
  WHERE t.first_on <= '2026-05-30'
) totals
WHERE copies_sold < 10
ORDER BY copies_sold, title;
