SELECT soloist, conductor, COUNT(*) AS pieces_together
FROM recitals
GROUP BY soloist, conductor
HAVING COUNT(*) >= 2
ORDER BY soloist, conductor;
