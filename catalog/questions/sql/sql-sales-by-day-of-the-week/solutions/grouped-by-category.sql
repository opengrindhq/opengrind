SELECT i.category AS category,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '1' THEN o.quantity END), 0) AS monday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '2' THEN o.quantity END), 0) AS tuesday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '3' THEN o.quantity END), 0) AS wednesday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '4' THEN o.quantity END), 0) AS thursday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '5' THEN o.quantity END), 0) AS friday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '6' THEN o.quantity END), 0) AS saturday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '0' THEN o.quantity END), 0) AS sunday
FROM catalog_items i
LEFT JOIN shop_orders o ON o.item_id = i.item_id
GROUP BY i.category
ORDER BY i.category;
