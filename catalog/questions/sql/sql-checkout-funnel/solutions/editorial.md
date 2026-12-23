A pottery shop logs every view, cart and purchase. We want to know how many visitors reach each step of the checkout in time order, and what share gets through from the step before.

Take four visitors: Ama, Bo, Cleo and Dev. Before any query, read their events in time order and mark the ones that count.

<figure data-figure="visits"></figure>

The hard part is that each step depends on the one before it. Which cart counts depends on the view time, and which purchase counts depends on that cart.

## Chain the steps in time order

### What goes wrong first

The quick idea is to count the visitors who have each kind of event. To see it on the rows, put each visitor's earliest view, cart and purchase side by side.

<figure data-figure="alone"></figure>

The counts ignore time. A tempting fix is to compare the three times in each row.

<figure data-figure="first-times"></figure>

Cleo is lost because we picked the cart before we knew the view time. So we work in a chain: find the view, then look for a cart after it, then for a purchase after that cart.

### Step 1: the first view

A visitor can view the shop many times but counts once. We keep the view events, group them by visitor and take the earliest time. The earliest one is safe to keep, because any cart after a later view is also after the first.

<figure data-figure="first-views"></figure>

We call this result `firsts`. It has one row for each visitor who reached `view`.

### Step 2: the first cart after that view

Now join `firsts` back to the events. The join asks for the same visitor, a `cart` event, and a time later than `view_at`. `MIN` then picks the earliest of the carts that are left.

<figure data-figure="carts-after"></figure>

The order of work matters here. The time test runs in the join, before `MIN`, so Cleo's early cart is gone when `MIN` looks. The test is `>` and not `>=`, because an event at the same time is not later.

The earliest cart that passes is safe for the same reason as the earliest view. Any purchase after a later cart also comes after this one.

### Step 3: the first purchase after that cart

The purchase step is the same join with other names. It starts from `carts`, so it can only find visitors who reached the cart.

<figure data-figure="buys-after"></figure>

If we started from `firsts` instead, a visitor who viewed and bought with no cart would be counted as a buyer.

### Step 4: a row for every step

We have three results, and the number of rows in each is the `users` of its step. We write one `SELECT` for each count and stack them with `UNION ALL`. Each one also carries `step_no`, a number that keeps the steps in order.

<figure data-figure="count-rows"></figure>

A shorter idea is to list the visitors under each step and use `GROUP BY step`. It fails when nobody reaches a step, as on this other day.

<figure data-figure="empty-step"></figure>

The output must have three rows on every day, so we keep the three separate counts.

### Step 5: the conversion

The conversion divides a step's users by the users of the step before. That number is on another row. `LAG`, a window function, reads a value from the row before. We give it the order with `ORDER BY step_no`.

<figure data-figure="share"></figure>

The conversion is NULL in two cases. The `view` row has no step before it. A step after one with 0 users has nothing to divide by, so a `CASE` tests for both before dividing. SQLite gives NULL when it divides by zero, but some databases stop with an error.

### The whole query

```sql
WITH firsts AS (
  SELECT visitor, MIN(at) AS view_at
  FROM kiln_shop_events
  WHERE step = 'view'
  GROUP BY visitor
),
carts AS (
  SELECT f.visitor, MIN(e.at) AS cart_at
  FROM firsts f
  JOIN kiln_shop_events e
    ON e.visitor = f.visitor AND e.step = 'cart' AND e.at > f.view_at
  GROUP BY f.visitor
),
buys AS (
  SELECT c.visitor, MIN(e.at) AS buy_at
  FROM carts c
  JOIN kiln_shop_events e
    ON e.visitor = c.visitor AND e.step = 'buy' AND e.at > c.cart_at
  GROUP BY c.visitor
),
counts AS (
  SELECT 'view' AS step, 1 AS step_no, (SELECT COUNT(*) FROM firsts) AS users
  UNION ALL
  SELECT 'cart', 2, (SELECT COUNT(*) FROM carts)
  UNION ALL
  SELECT 'buy', 3, (SELECT COUNT(*) FROM buys)
)
SELECT step, users,
  CASE
    WHEN step_no = 1 THEN NULL
    WHEN LAG(users) OVER (ORDER BY step_no) = 0 THEN NULL
    ELSE ROUND(1.0 * users / LAG(users) OVER (ORDER BY step_no), 2)
  END AS conversion
FROM counts
ORDER BY step_no;
```

The times are text, but comparing them with `>` is safe. They run from year to second with fixed widths, so text order is time order.

### In the interview

Say the rule first: a step counts only after the step before it, and each visitor counts once. Ask whether two events at the same time are in order. Then say that you will chain the steps, because the cart you need depends on the view time.

Test small tables by hand:

- a visitor who views twice, and one who buys before adding to the cart
- a visitor who adds before viewing and adds again after it
- a cart in the same second as the view
- a table where nobody buys, and an empty table

For scale, each of the three steps reads the events once and matches each event to its visitor from the step before. So the work grows with the number of events. An index on `(visitor, step, at)` keeps one visitor's events of one kind together, in time order. The database can then go straight to the first cart after a given time, which helps most when few visitors reach the step before.

At mid level, get the chain, the strict `>` and the NULLs right. At senior level, also explain why picking the earliest cart too soon loses visitors, and how you would add a time limit, such as buying within a day of the first view.

### Check yourself

1. In step 1, why does Ama have two view events but one row, and why is the earlier one safe to keep?
2. In step 2, what happens to Cleo if `MIN` runs before the time test?
3. In step 3, why does the join start from `carts` and not from `firsts`?
4. In step 4, which row goes missing with `GROUP BY step`, and when?
5. In step 5, which rows have a NULL conversion, and what does the division give without `1.0`?
