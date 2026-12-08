SELECT a.topping_name || ', ' || b.topping_name || ', ' || c.topping_name AS combination,
       printf('%.2f', a.cost + b.cost + c.cost) AS total_cost
FROM pizza_toppings a
JOIN pizza_toppings b ON b.topping_name <> a.topping_name
JOIN pizza_toppings c ON c.topping_name <> a.topping_name AND c.topping_name <> b.topping_name
ORDER BY ROUND(a.cost + b.cost + c.cost, 2) DESC, combination ASC;
