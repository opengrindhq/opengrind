Tickets for a concert are on sale. Each ticket has a price.

Customers arrive one at a time, in order. Each one names a budget, the most they are willing to pay. A customer buys the most expensive unsold ticket that costs no more than their budget, and that ticket is then sold. If no unsold ticket fits the budget, the customer gets nothing.

Return one entry per customer, in arrival order: the price that customer paid, or -1 if they bought nothing.

## Constraints

- `1 <= prices.length <= 10^5`
- `1 <= budgets.length <= 10^5`
- `1 <= prices[i] <= 10^9`
- `0 <= budgets[i] <= 10^9`
