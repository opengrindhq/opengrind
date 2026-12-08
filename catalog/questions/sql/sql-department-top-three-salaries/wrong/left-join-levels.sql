WITH ranked AS (
  SELECT b.branch_name,
         l.full_name AS librarian_name,
         l.annual_pay,
         DENSE_RANK() OVER (PARTITION BY b.branch_id ORDER BY l.annual_pay DESC) AS pay_level
  FROM branches AS b
  LEFT JOIN librarians AS l ON l.branch_id = b.branch_id
)
SELECT branch_name, librarian_name, annual_pay
FROM ranked
WHERE pay_level <= 3
ORDER BY branch_name, annual_pay DESC, librarian_name;
