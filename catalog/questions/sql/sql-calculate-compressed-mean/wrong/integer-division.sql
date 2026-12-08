SELECT ROUND(SUM(items_in_order * times_placed) / SUM(times_placed), 2) AS mean_items
FROM canteen_tallies;
