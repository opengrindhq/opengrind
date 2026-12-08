A pizzeria keeps one row for each topping it sells. Each row of `pizza_toppings` has a `topping_name`, which is never repeated, and a `cost`, the price of that topping on one pizza. Neither column is ever NULL. The table may hold fewer than three toppings, or none.

List every set of exactly three different toppings. A set is an unordered choice, so the same three toppings must appear only once, however they could be arranged. No topping may appear twice in one set.

For each set, build `combination`: the three names in alphabetical order (plain text order, so capital letters come before lower-case ones), joined with a comma and a space, such as `Basil, Corn, Olive`. Build `total_cost`: the sum of the three costs, written as text with exactly two decimal places, such as `2.80`.

If the table holds fewer than three toppings, nothing is returned.

## Output

Two columns: `combination` and `total_cost`. One row for each set. Rows are sorted by the numeric total, highest first. Costs have at most two decimal places. Totals are compared at the cent, so two sets whose totals print the same count as tied. Where two sets have the same total, those rows are sorted by `combination` from A to Z. Each combination appears once.
