SELECT grid_x AS first_x, grid_y AS first_y, grid_y AS second_x, grid_x AS second_y
FROM plot_stakes a
WHERE grid_x < grid_y
  AND EXISTS (SELECT 1 FROM plot_stakes b WHERE b.grid_x = a.grid_y AND b.grid_y = a.grid_x)
UNION
SELECT grid_x, grid_y, grid_x, grid_y
FROM plot_stakes a
WHERE grid_x = grid_y
  AND (SELECT COUNT(*) FROM plot_stakes b WHERE b.grid_x = a.grid_x AND b.grid_y = a.grid_y) >= 2
ORDER BY first_x, first_y;
