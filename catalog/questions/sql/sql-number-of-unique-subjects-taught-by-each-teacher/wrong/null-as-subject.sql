SELECT tutor, COUNT(DISTINCT COALESCE(subject, 'none')) AS subject_count
FROM class_listings
GROUP BY tutor
ORDER BY tutor;
