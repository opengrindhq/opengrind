SELECT sailed_on,
       ROUND(SUM(CASE WHEN cancelled_by IS NOT NULL THEN 1 ELSE 0 END) * 1.0 / COUNT(*), 4) AS cancelled_share
FROM crossings
WHERE sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
GROUP BY sailed_on
ORDER BY sailed_on;
