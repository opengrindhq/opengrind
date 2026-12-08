You are planning a dessert. The shop has `base_costs`, a list of ice cream bases, and `topping_costs`, a list of toppings, each with its price. Build one dessert with these rules:

- Pick exactly one base.
- Pick any number of toppings, including none. Each topping can be taken zero, one or two times.

The cost of the dessert is the price of the base plus the price of every topping taken. Given the number `target`, return the total cost that is closest to `target`. If two totals are equally close, return the lower one.

## Constraints

- `1 <= base_costs.length <= 10`
- `1 <= topping_costs.length <= 10`
- `1 <= base_costs[i] <= 10^4`
- `1 <= topping_costs[i] <= 10^4`
- `1 <= target <= 10^4`
