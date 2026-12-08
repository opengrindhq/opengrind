SELECT tutor, COUNT(*) AS subject_count
FROM class_listings
GROUP BY tutor
ORDER BY tutor;
