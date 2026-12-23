SELECT tutor, COUNT(DISTINCT subject) AS subject_count
FROM class_listings
WHERE subject IS NOT NULL
GROUP BY tutor
ORDER BY tutor;
