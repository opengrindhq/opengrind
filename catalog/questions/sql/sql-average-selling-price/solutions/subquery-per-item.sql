SELECT i.item_name AS item_name,
       ROUND(COALESCE(
         (SELECT SUM(s.units * p.unit_price)
          FROM stall_sales s
          JOIN stall_prices p ON p.item_code = s.item_code
                             AND s.sold_on >= p.valid_from
                             AND s.sold_on <= p.valid_to
          WHERE s.item_code = i.item_code)
         / (SELECT SUM(s2.units) FROM stall_sales s2 WHERE s2.item_code = i.item_code),
       0), 2) AS average_price
FROM stall_items i
ORDER BY i.item_name;
