An online pottery shop logs what its visitors do. Each row of `kiln_shop_events` is one event, with its own `event_id`. `visitor` is the visitor's name, `step` is 'view', 'cart' or 'buy', and `at` is the time as text, in the form 'YYYY-MM-DD HH:MM:SS'. No column is NULL. A visitor can have any number of events of each kind, in any order.

Count the visitors who reach each step of the checkout, in time order:

- `view`: the visitor has a `view` event. Their view time is the time of the earliest one.
- `cart`: the visitor has a `cart` event later than their view time. Their cart time is the time of the earliest such event.
- `buy`: the visitor has a `buy` event later than their cart time.

Later means strictly later, so an event at the same time does not count. A visitor who does not reach a step does not reach the steps after it. Each visitor counts once for each step they reach.

For each step, return `users`, the number of visitors who reached it, and `conversion`, its `users` divided by the `users` of the step before. Round `conversion` to two decimals, after dividing. It is NULL for `view`, and for any step where the step before has 0 users.

## Output

Three columns: `step`, `users`, `conversion`. Always three rows, in the order `view`, `cart`, `buy`, even when a step has no users or the table is empty.
