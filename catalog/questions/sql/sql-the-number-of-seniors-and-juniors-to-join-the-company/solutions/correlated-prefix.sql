WITH senior_pref AS (
  SELECT a.salary AS salary,
         (SELECT SUM(b.salary) FROM applicants b
          WHERE b.grade = 'senior'
            AND (b.salary < a.salary OR (b.salary = a.salary AND b.applicant_id <= a.applicant_id))) AS upto
  FROM applicants a
  WHERE a.grade = 'senior'
),
senior_hires AS (
  SELECT salary FROM senior_pref WHERE upto <= 100000
),
leftover AS (
  SELECT 100000 - COALESCE((SELECT SUM(salary) FROM senior_hires), 0) AS amount
),
junior_pref AS (
  SELECT a.salary AS salary,
         (SELECT SUM(b.salary) FROM applicants b
          WHERE b.grade = 'junior'
            AND (b.salary < a.salary OR (b.salary = a.salary AND b.applicant_id <= a.applicant_id))) AS upto
  FROM applicants a
  WHERE a.grade = 'junior'
),
junior_hires AS (
  SELECT salary FROM junior_pref WHERE upto <= (SELECT amount FROM leftover)
)
SELECT 'senior' AS grade, (SELECT COUNT(*) FROM senior_hires) AS hired
UNION ALL
SELECT 'junior' AS grade, (SELECT COUNT(*) FROM junior_hires) AS hired;
