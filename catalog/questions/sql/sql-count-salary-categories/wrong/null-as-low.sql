SELECT 'low' AS band, COUNT(*) AS member_count
FROM members
WHERE household_income < 30000 OR household_income IS NULL
UNION ALL
SELECT 'average', COUNT(*)
FROM members
WHERE household_income BETWEEN 30000 AND 60000
UNION ALL
SELECT 'high', COUNT(*)
FROM members
WHERE household_income > 60000;
