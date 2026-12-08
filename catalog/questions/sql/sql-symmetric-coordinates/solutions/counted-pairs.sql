WITH counted AS (
  SELECT grid_x AS x, grid_y AS y, COUNT(*) AS n
  FROM plot_stakes
  GROUP BY grid_x, grid_y
)
SELECT a.x AS first_x, a.y AS first_y, b.x AS second_x, b.y AS second_y
FROM counted a
JOIN counted b ON b.x = a.y AND b.y = a.x
WHERE a.x < a.y OR (a.x = a.y AND a.n >= 2)
ORDER BY first_x, first_y;
