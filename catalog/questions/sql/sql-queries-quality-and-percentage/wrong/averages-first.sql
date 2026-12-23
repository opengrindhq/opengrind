SELECT phrase,
       ROUND(1.0 * AVG(stars) / AVG(slot), 2) AS slot_score,
       ROUND(100.0 * SUM(CASE WHEN stars < 3 THEN 1 ELSE 0 END) / COUNT(*), 2) AS poor_percent
FROM result_ratings
GROUP BY phrase
ORDER BY phrase;
