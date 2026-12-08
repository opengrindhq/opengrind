WITH crew AS (
  SELECT pay_month, crew_group, AVG(monthly_pay) AS crew_avg
  FROM ferry_pay_slips
  GROUP BY pay_month, crew_group
),
month_avg AS (
  SELECT pay_month, AVG(crew_avg) AS company_avg
  FROM crew
  GROUP BY pay_month
)
SELECT c.pay_month AS pay_month,
       c.crew_group AS crew_group,
       CASE WHEN c.crew_avg > m.company_avg THEN 'above'
            WHEN c.crew_avg < m.company_avg THEN 'below'
            ELSE 'same' END AS verdict
FROM crew c
JOIN month_avg m ON m.pay_month = c.pay_month
ORDER BY c.pay_month, c.crew_group;
