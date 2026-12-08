SELECT pairs.tutor AS tutor, COUNT(pairs.subject) AS subject_count
FROM (SELECT DISTINCT tutor, subject FROM class_listings) pairs
GROUP BY pairs.tutor
ORDER BY pairs.tutor;
