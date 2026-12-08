SELECT soloist, conductor, COUNT(*) AS pieces_together
FROM recitals
GROUP BY soloist, conductor
HAVING COUNT(*) >= 3
ORDER BY soloist, conductor;
