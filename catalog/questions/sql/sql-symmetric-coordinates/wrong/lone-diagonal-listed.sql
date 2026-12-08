SELECT DISTINCT a.grid_x AS first_x, a.grid_y AS first_y, b.grid_x AS second_x, b.grid_y AS second_y
FROM plot_stakes a
JOIN plot_stakes b ON b.grid_x = a.grid_y AND b.grid_y = a.grid_x
WHERE a.grid_x <= a.grid_y
ORDER BY first_x, first_y;
