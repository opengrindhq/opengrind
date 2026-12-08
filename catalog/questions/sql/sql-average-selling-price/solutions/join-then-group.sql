SELECT i.item_name AS item_name,
       ROUND(COALESCE(SUM(s.units * p.unit_price) / SUM(s.units), 0), 2) AS average_price
FROM stall_items i
LEFT JOIN stall_sales s ON s.item_code = i.item_code
LEFT JOIN stall_prices p ON p.item_code = s.item_code
                        AND s.sold_on >= p.valid_from
                        AND s.sold_on <= p.valid_to
GROUP BY i.item_code, i.item_name
ORDER BY i.item_name;
