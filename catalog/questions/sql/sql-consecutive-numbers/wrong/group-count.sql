SELECT passengers
FROM ferry_headcounts
GROUP BY passengers
HAVING COUNT(*) >= 3;
