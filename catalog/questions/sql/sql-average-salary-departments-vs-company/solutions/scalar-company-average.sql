SELECT g.pay_month AS pay_month,
       g.crew_group AS crew_group,
       CASE WHEN g.crew_avg > (SELECT AVG(s.monthly_pay) FROM ferry_pay_slips s WHERE s.pay_month = g.pay_month) THEN 'above'
            WHEN g.crew_avg < (SELECT AVG(s.monthly_pay) FROM ferry_pay_slips s WHERE s.pay_month = g.pay_month) THEN 'below'
            ELSE 'same' END AS verdict
FROM (SELECT pay_month, crew_group, AVG(monthly_pay) AS crew_avg
      FROM ferry_pay_slips
      GROUP BY pay_month, crew_group) g
ORDER BY g.pay_month, g.crew_group;
