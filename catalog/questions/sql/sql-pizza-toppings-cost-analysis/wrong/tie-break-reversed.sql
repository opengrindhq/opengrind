WITH combos AS (
  SELECT a.topping_name AS n1,
         b.topping_name AS n2,
         c.topping_name AS n3,
         ROUND(a.cost + b.cost + c.cost, 2) AS total
  FROM pizza_toppings a
  JOIN pizza_toppings b ON b.topping_name > a.topping_name
  JOIN pizza_toppings c ON c.topping_name > b.topping_name
)
SELECT n1 || ', ' || n2 || ', ' || n3 AS combination,
       printf('%.2f', total) AS total_cost
FROM combos
ORDER BY total_cost DESC, combination DESC;
