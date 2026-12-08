WITH ranked AS (
  SELECT b.branch_name,
         l.full_name AS librarian_name,
         l.annual_pay,
         RANK() OVER (PARTITION BY l.branch_id ORDER BY l.annual_pay DESC) AS place
  FROM librarians AS l
  JOIN branches AS b ON b.branch_id = l.branch_id
)
SELECT branch_name, librarian_name, annual_pay
FROM ranked
WHERE place <= 3
ORDER BY branch_name, annual_pay DESC, librarian_name;
