Tickets for a concert are on sale, and `prices` holds the price of each one. Prices may repeat.

Customers arrive one at a time, in the order of `budgets`. Each one buys the most expensive unsold ticket that costs no more than their budget. That ticket is then sold. If no unsold ticket fits the budget, the customer buys nothing.

<figure data-figure="question"></figure>

Return one number per customer, in arrival order: the price they paid, or `-1` if they bought nothing.

## Constraints

- `1 <= prices.length <= 10^5`
- `1 <= budgets.length <= 10^5`
- `1 <= prices[i] <= 10^9`
- `0 <= budgets[i] <= 10^9`
