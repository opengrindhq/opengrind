SELECT p.pay_month AS pay_month,
       p.crew_group AS crew_group,
       CASE WHEN AVG(p.monthly_pay) > c.company_avg THEN 'above'
            WHEN AVG(p.monthly_pay) < c.company_avg THEN 'below'
            ELSE 'same' END AS verdict
FROM ferry_pay_slips p
JOIN (SELECT pay_month, AVG(monthly_pay) AS company_avg
      FROM ferry_pay_slips
      GROUP BY pay_month) c
  ON c.pay_month = p.pay_month
GROUP BY p.pay_month, p.crew_group, c.company_avg
ORDER BY p.pay_month, p.crew_group;
