A pottery studio sells glazed mugs and vases online. Each row of `kiln_shop_events` is one thing a visitor did on the shop. `visitor` is the visitor's name, `step` is one of 'view', 'cart' or 'buy', and `at` is when it happened, as text in the form 'YYYY-MM-DD HH:MM:SS'. None of the three columns is ever NULL. A visitor can have many events of the same kind, and some visitors have no events of some kinds.

The checkout has three steps. A visitor reaches a step only if they reached the step before it, in time order:

- `view`: the visitor has at least one `view` event. Their view time is the time of their earliest `view` event.
- `cart`: the visitor has a `cart` event strictly later than their view time. Their cart time is the time of the earliest such `cart` event.
- `buy`: the visitor has a `buy` event strictly later than their cart time.

Events at the same time are not later than each other. A step that is out of order does not count, and nothing after it counts either. Each visitor counts once for each step, however many events they have.

For each step, report `users`, the number of visitors who reached it. Also report `conversion`: the `users` of this step divided by the `users` of the step before it, rounded to two decimals. Divide the two counts exactly, and round only the result. The `conversion` is NULL on the `view` row. It is also NULL on the `cart` and `buy` rows when the step before has no users.

If the table is empty, every step still gets a row, with `users` 0 and `conversion` NULL.

## Output

Three columns: `step`, `users`, `conversion`. One row for each step, in the order `view`, `cart`, `buy`. The order is fixed, and each step appears once.
