A pizzeria keeps one row in `pizza_toppings` for each topping it sells. `topping_name` is never repeated. `cost` is the price of that topping on one pizza, with at most two decimal places. No column is ever NULL.

Return every set of exactly three different toppings, with its total cost. The order of the toppings doesn't make a new set, so each set appears once.

- `combination` is the three names joined with a comma and a space, such as `Basil, Corn, Olive`. The names go from A to Z in plain text order, where every capital letter comes before every small one.
- `total_cost` is the sum of the three costs, as text with exactly two decimal places, such as `2.80`.

If the table has fewer than three toppings, return no rows.

## Output

Two columns, in this order: `combination` and `total_cost`. Order the rows by the total as a number, highest first. Sets whose totals are equal to the cent are tied, and tied sets are ordered by `combination` from A to Z, in the same plain text order.
