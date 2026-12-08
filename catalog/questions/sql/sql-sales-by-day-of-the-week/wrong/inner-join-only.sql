SELECT i.category AS category,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '1' THEN o.quantity ELSE 0 END) AS monday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '2' THEN o.quantity ELSE 0 END) AS tuesday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '3' THEN o.quantity ELSE 0 END) AS wednesday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '4' THEN o.quantity ELSE 0 END) AS thursday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '5' THEN o.quantity ELSE 0 END) AS friday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '6' THEN o.quantity ELSE 0 END) AS saturday,
  SUM(CASE WHEN strftime('%w', o.ordered_on) = '0' THEN o.quantity ELSE 0 END) AS sunday
FROM catalog_items i
JOIN shop_orders o ON o.item_id = i.item_id
GROUP BY i.category
ORDER BY i.category;
