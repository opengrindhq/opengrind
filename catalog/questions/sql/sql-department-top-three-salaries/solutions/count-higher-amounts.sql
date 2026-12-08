SELECT b.branch_name,
       l.full_name AS librarian_name,
       l.annual_pay
FROM librarians AS l
JOIN branches AS b ON b.branch_id = l.branch_id
WHERE (
  SELECT COUNT(DISTINCT higher.annual_pay)
  FROM librarians AS higher
  WHERE higher.branch_id = l.branch_id
    AND higher.annual_pay > l.annual_pay
) < 3
ORDER BY b.branch_name, l.annual_pay DESC, l.full_name;
