SELECT CASE
         WHEN household_income < 30000 THEN 'low'
         WHEN household_income <= 60000 THEN 'average'
         WHEN household_income > 60000 THEN 'high'
       END AS band,
       COUNT(*) AS member_count
FROM members
WHERE household_income IS NOT NULL
GROUP BY band;
