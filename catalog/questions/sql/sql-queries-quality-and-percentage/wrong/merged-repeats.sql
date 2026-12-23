SELECT phrase,
       ROUND(AVG(1.0 * stars / slot), 2) AS slot_score,
       ROUND(100.0 * SUM(CASE WHEN stars < 3 THEN 1 ELSE 0 END) / COUNT(*), 2) AS poor_percent
FROM (SELECT DISTINCT phrase, slot, stars FROM result_ratings) AS ratings
GROUP BY phrase
ORDER BY phrase;
