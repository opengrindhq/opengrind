WITH good AS (
  SELECT phrase, COUNT(*) AS good_rows
  FROM result_ratings
  WHERE stars >= 3
  GROUP BY phrase
)
SELECT r.phrase,
       ROUND(AVG(1.0 * r.stars / r.slot), 2) AS slot_score,
       ROUND(100.0 * (COUNT(*) - g.good_rows) / COUNT(*), 2) AS poor_percent
FROM result_ratings r
JOIN good g ON g.phrase = r.phrase
GROUP BY r.phrase
ORDER BY r.phrase;
