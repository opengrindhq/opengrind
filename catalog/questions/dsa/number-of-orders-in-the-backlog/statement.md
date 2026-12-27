A list `orders` describes batches of orders. Each entry `[price, amount, type]` means `amount` identical orders at `price`. Type `0` is a batch of buy orders, and type `1` is a batch of sell orders. Batches are placed in list order, and every order in a batch is placed before the next batch starts.

<figure data-figure="question"></figure>

The backlog holds the orders that are not filled yet. It starts empty.

- **A buy order** at price `p` looks at the cheapest sell order in the backlog. If that sell price is at most `p`, both orders are filled and leave. Otherwise the buy order joins the backlog.
- **A sell order** at price `p` looks at the highest-priced buy order in the backlog. If that buy price is at least `p`, both orders are filled and leave. Otherwise the sell order joins the backlog.

Return the number of orders in the backlog after every batch has been placed, modulo 1000000007.

## Constraints

- `1 <= orders.length <= 10^5`
- Each `orders[i]` has exactly three numbers.
- `1 <= price, amount <= 10^9`
- The type is `0` or `1`.
