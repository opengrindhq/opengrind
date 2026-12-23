A shop files each item in a category and records every order line with its date. We want one row for each category and one column for each weekday, holding the units ordered on that day.

Follow a small shop with three categories: Mugs, Candles and Vases.

<figure data-figure="shop"></figure>

The question is hard because the answer must show things that never happened. Vases was never ordered, yet it needs a row. Mugs sold nothing on a Tuesday, yet that cell must show 0.

## Keep every item and total each weekday per category

### Step 1: keep the category nobody ordered

The category is in one table and the quantity is in the other, so we join them. Step through the same join twice: first plain, then left.

<figure data-figure="which-join"></figure>

We use the left join and start it from `catalog_items`. That table decides which categories appear, whether they sold anything or not.

### Step 2: find each order's weekday

The answer has a column for each weekday, but a row only has a date such as `2026-03-08`. In SQLite, `strftime('%w', ordered_on)` turns the date into a day number. The trap is which day the numbers start from.

<figure data-figure="day-number"></figure>

The number is text, so we compare it with `'1'` for Monday, up to `'6'` for Saturday. Sunday is `'0'`, even though its column comes last. A wrong start is easy to miss, because every total is still there, just one column over.

### Step 3: give each day its own column

We still have one row for each order line. We want one row for each category, with its quantities spread over the day columns. Turning row values into columns like this is called a **pivot**.

A `CASE` does the spreading. For monday it is `CASE WHEN strftime('%w', o.ordered_on) = '1' THEN o.quantity END`. With no `ELSE`, every other row gives NULL. Then `GROUP BY i.category` gathers a category's rows, and `SUM` adds each column.

<figure data-figure="spread"></figure>

Two items and two different Mondays all land in the same Mugs cell. That is what we want: the group is the category, and the column is the weekday, not the date.

### Step 4: show 0 on a quiet day

The rows and the sums are right, but the quiet days are blank.

<figure data-figure="quiet-days"></figure>

`COALESCE(x, 0)` returns `x` unless it is NULL, and then it returns 0. It goes around each of the seven sums.

Writing `ELSE 0` inside the `CASE` also works here. The left join gives every category at least one row, so each sum has at least one number to add.

### The whole query

Put the steps together, write out all seven days, and sort by category.

```sql
SELECT i.category AS category,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '1' THEN o.quantity END), 0) AS monday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '2' THEN o.quantity END), 0) AS tuesday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '3' THEN o.quantity END), 0) AS wednesday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '4' THEN o.quantity END), 0) AS thursday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '5' THEN o.quantity END), 0) AS friday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '6' THEN o.quantity END), 0) AS saturday,
  COALESCE(SUM(CASE WHEN strftime('%w', o.ordered_on) = '0' THEN o.quantity END), 0) AS sunday
FROM catalog_items i
LEFT JOIN shop_orders o ON o.item_id = i.item_id
GROUP BY i.category
ORDER BY i.category;
```

<figure data-figure="result"></figure>

### In the interview

Say first which table decides the rows, and that a category with no orders keeps its row. Then ask how the database numbers its weekdays. The function and the starting day differ from one database to another, so check one date you know before you trust the columns.

Test by hand a category that was never ordered, a weekday with no orders, and an order on a Sunday. Then test two orders on different Mondays, which must add up in one cell.

The query reads each item and each order line once, and works out all seven days in that one pass. Seven separate queries would read the orders seven times. An index on `shop_orders(item_id)` lets the join find an item's order lines without scanning the table. Gathering the joined rows by category then takes a sort or a hash table.

At mid level, get the left join, the day numbers and the zeros right. At senior level, also say why the sum of nothing is NULL. Then say what you would do if the shop asked for a date range: put it in the join condition, because a `WHERE` on the order's date would drop Vases again.

### Check yourself

1. In step 1, why can no later clause bring Vases back after a plain join?
2. In step 2, under which column does a Sunday order land if you take 0 to mean Monday?
3. In step 3, which two rows add up to the monday total for Mugs, and what do they have in common?
4. In step 4, why does `SUM` give NULL for Mugs on a Tuesday, and not 0?
