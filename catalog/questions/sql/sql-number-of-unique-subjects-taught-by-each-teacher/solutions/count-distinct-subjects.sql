SELECT tutor, COUNT(DISTINCT subject) AS subject_count
FROM class_listings
GROUP BY tutor
ORDER BY tutor;
