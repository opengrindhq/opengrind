SELECT tutor, COUNT(DISTINCT dept) AS subject_count
FROM class_listings
GROUP BY tutor
ORDER BY tutor;
