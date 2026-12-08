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
junior_hires AS (
  SELECT salary FROM ordered
  WHERE grade = 'junior' AND running <= 100000
)
SELECT 'senior' AS grade, (SELECT COUNT(*) FROM senior_hires) AS hired
UNION ALL
SELECT 'junior' AS grade, (SELECT COUNT(*) FROM junior_hires) AS hired;
