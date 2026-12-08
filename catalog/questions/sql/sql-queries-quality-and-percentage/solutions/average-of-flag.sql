SELECT phrase,
       ROUND(AVG(1.0 * stars / slot), 2) AS slot_score,
       ROUND(100.0 * AVG(stars < 3), 2) AS poor_percent
FROM result_ratings
GROUP BY phrase
ORDER BY phrase;
