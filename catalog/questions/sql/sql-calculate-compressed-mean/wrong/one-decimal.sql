SELECT ROUND(SUM(items_in_order * times_placed) * 1.0 / SUM(times_placed), 1) AS mean_items
FROM canteen_tallies;
