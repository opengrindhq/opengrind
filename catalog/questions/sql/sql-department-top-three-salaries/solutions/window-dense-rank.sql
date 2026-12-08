WITH levels AS (
  SELECT b.branch_name,
         l.full_name AS librarian_name,
         l.annual_pay,
         DENSE_RANK() OVER (PARTITION BY l.branch_id ORDER BY l.annual_pay DESC) AS pay_level
  FROM librarians AS l
  JOIN branches AS b ON b.branch_id = l.branch_id
)
SELECT branch_name, librarian_name, annual_pay
FROM levels
WHERE pay_level <= 3
ORDER BY branch_name, annual_pay DESC, librarian_name;
