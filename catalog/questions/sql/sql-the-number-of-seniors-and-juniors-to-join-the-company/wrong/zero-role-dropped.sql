WITH ordered AS (
  SELECT applicant_id, grade, salary,
         SUM(salary) OVER (
           PARTITION BY grade
           ORDER BY salary, applicant_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS running
  FROM applicants
),
senior_hires AS (
  SELECT salary FROM ordered
  WHERE grade = 'senior' AND running <= 100000
),
leftover AS (
  SELECT 100000 - COALESCE((SELECT SUM(salary) FROM senior_hires), 0) AS amount
),
junior_hires AS (
  SELECT salary FROM ordered
  WHERE grade = 'junior' AND running <= (SELECT amount FROM leftover)
)
SELECT grade, COUNT(*) AS hired
FROM (
  SELECT 'senior' AS grade FROM senior_hires
  UNION ALL
  SELECT 'junior' AS grade FROM junior_hires
)
GROUP BY grade;
