A pizzeria wants every set of three toppings, with what each set costs. Here is a small menu, and its sets worked out by hand.

<figure data-figure="menu"></figure>

The hard part is getting each set once. Three names can be written in six orders, and a query will return all six unless we stop it.

## Three ascending names, summed

### Why different names are not enough

A set needs three toppings from one table. So we join the table to itself, a self-join: we read it three times, under the names `a`, `b` and `c`. The first idea is to ask that the three names differ, with `<>`.

<figure data-figure="arrangements"></figure>

`DISTINCT` can't remove the repeats, because each row's text is different. We need a rule that only one of the six orders passes. The rule is that each name comes after the one before it.

### Build the sets name by name

The rule goes into the two joins. `b` must come after `a`, and `c` must come after `b`.

<figure data-figure="build"></figure>

`>` compares plain text, where every capital letter comes before every small one. That is the order the statement asks for.

We need no third test to compare `a` with `c`. If `b` is after `a` and `c` is after `b`, then `c` is after `a` too.

A menu with fewer than three toppings needs no special case. No row can find a third name, so the result is empty.

### Two rules that look the same

The first near miss is `>=`. It lets a topping stand next to itself.

<figure data-figure="itself"></figure>

The second near miss compares `topping_id`. It gives the right number of rows, so it is easy to trust.

<figure data-figure="by-id"></figure>

### Add the costs

Each joined row holds three toppings, so the total is `a.cost + b.cost + c.cost`. There is no `GROUP BY`, because the three costs are already in one row.

<figure data-figure="sums"></figure>

The statement compares totals at the cent, so we round before we sort. Costs have at most two decimals, so rounding only removes the stray digits.

### Sort the number, print the text

The answer shows the total as text with two decimals. `printf('%.2f', total)` writes it. That text is for reading, not for sorting.

<figure data-figure="text-order"></figure>

We compute the number in a `WITH`, a named query that comes first, and call it `total`. The query that reads it sorts by `total` and prints `total_cost`.

### Break the tie

Two sets can cost the same. The statement then asks for `combination` from A to Z.

<figure data-figure="ties"></figure>

`DESC` belongs to `total` only. The second key is ascending, so it needs its own `ASC`, or nothing, since ascending is the default.

Here is the whole query. `||` joins pieces of text.

```sql
WITH combos AS (
  SELECT a.topping_name AS n1,
         b.topping_name AS n2,
         c.topping_name AS n3,
         ROUND(a.cost + b.cost + c.cost, 2) AS total
  FROM pizza_toppings a
  JOIN pizza_toppings b ON b.topping_name > a.topping_name
  JOIN pizza_toppings c ON c.topping_name > b.topping_name
)
SELECT n1 || ', ' || n2 || ', ' || n3 AS combination,
       printf('%.2f', total) AS total_cost
FROM combos
ORDER BY total DESC, combination ASC;
```

### In the interview

Say the rule first: each name comes after the one before it, so each set has one order. Then say how many rows you expect. For `n` toppings it is `n(n-1)(n-2)/6`, so four toppings give four sets.

Test it on small tables:

- exactly three toppings, which give one row
- two toppings, or none, which give no rows
- toppings that were not added in A to Z order
- two sets with the same total
- totals on both sides of ten

No column can be `NULL` here. If `cost` could be, the sum would be `NULL` too, so ask what such a set should show.

`topping_name` is unique, so the database already keeps an index on it, a sorted copy it can search. Each join can jump to the names after the current one. The sets themselves are the real cost: they grow with the cube of the menu, and a hundred toppings already make over 160,000. All of them must then be sorted, and no index can help, because the total is computed.

A mid-level answer gets each set once and in the right order. A senior answer also predicts the row count, explains why the total is rounded before the sort, and asks whether anyone needs every set or only the most expensive ones.

### Check yourself

- Why does `<>` return each set six times?
- Which two toppings can never be `a` in a finished row, and why?
- What does `>=` let in that `>` does not?
- Comparing ids gives the right number of rows. What is wrong with them?
- Why can two sets with equal totals fail to tie before rounding?
- Why does the query sort by `total` and not by `total_cost`?
