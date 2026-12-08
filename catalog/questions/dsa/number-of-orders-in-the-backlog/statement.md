A list `orders` describes batches of orders. Each entry `[price, amount, type]` means `amount` identical orders at `price`. Type `0` is a batch of buy orders, and type `1` is a batch of sell orders. Batches are placed in list order, and every order in a batch is placed before the next batch starts.

A backlog holds orders that have not been filled yet. It starts empty. When a buy order arrives at price `p`, look at the cheapest sell order in the backlog. If that sell price is at most `p`, the two orders are filled and both leave the backlog. Repeat with the next cheapest sell order until the buy order is filled or no sell order is cheap enough. A buy order that is still unfilled joins the backlog.

Sell orders work the same way against the highest-priced buy order in the backlog: a sell at price `p` fills against a buy whose price is at least `p`. A sell that is still unfilled joins the backlog.

Return the number of orders in the backlog after every batch has been placed, modulo 1000000007.

## Constraints

- `1 <= orders.length <= 10^5`
- Each `orders[i]` has exactly three numbers.
- `1 <= price, amount <= 10^9`
- The type is `0` or `1`.
