A bakery wants the customers who bought sourdough and brioche, and never a croissant.

We follow four customers and their nine rows.

<figure data-figure="meet"></figure>

"Both" and "never" are about all of a customer's rows together. `WHERE` looks at one row at a time, and one row holds one item. That gap is what makes the question hard.

## Check each customer's whole history

### Step 1: start from the sourdough rows

The first idea is often `WHERE item = 'sourdough' AND item = 'brioche'`. Run both tests on every row and see what passes.

<figure data-figure="one-row"></figure>

One row can prove one purchase and no more. So we let `WHERE item = 'sourdough'` prove the first one. That leaves customers 21, 22 and 23, and customer 21 has two rows.

### Step 2: look for a brioche

A second purchase is on a second row, so we search the table again. The search is a subquery that uses a column of the outer row, called a correlated subquery:

```sql
SELECT 1
FROM till_receipts b
WHERE b.customer_id = t.customer_id
  AND b.item = 'brioche'
```

Here `t` is the sourdough row being tested, and `b` is any row of the same table. `EXISTS` is true when the subquery finds at least one row.

<figure data-figure="brioche"></figure>

Only the existence of a row matters, so the subquery selects a plain `1`.

### Step 3: look for no croissant

Customer 23 has all three items and is still in. A tempting fix is to add `AND t.item <> 'croissant'`. The picture shows why that changes nothing, and what works instead.

<figure data-figure="croissant"></figure>

"Never" means that a search through all of the customer's rows finds nothing. That is what `NOT EXISTS` says.

### Step 4: list each customer once

Every test is done, but the rows are still sourdough rows, not customers.

<figure data-figure="once"></figure>

The result must also be sorted, so the query ends with `ORDER BY t.customer_id`. `DISTINCT` alone promises no order.

Some people join to the brioche rows instead of checking for one. Then repeat purchases multiply. To see it, we need a customer who bought both items several times.

<figure data-figure="pairs"></figure>

A join with `DISTINCT` also gives the right customers, but it builds all those pairs first. We only want to know whether a brioche is there, so we ask only that.

### The whole query

```sql
SELECT DISTINCT t.customer_id
FROM till_receipts t
WHERE t.item = 'sourdough'
  AND EXISTS (
    SELECT 1
    FROM till_receipts b
    WHERE b.customer_id = t.customer_id
      AND b.item = 'brioche'
  )
  AND NOT EXISTS (
    SELECT 1
    FROM till_receipts c
    WHERE c.customer_id = t.customer_id
      AND c.item = 'croissant'
  )
ORDER BY t.customer_id;
```

We could start from the brioche rows and check for a sourdough. The answer is the same.

### In the interview

Say first that each customer is judged on all of their rows. Then name the three questions: is there a sourdough, is there a brioche, is there no croissant?

Test it on small tables:

- a customer with all three items;
- a customer with sourdough and croissant but no brioche;
- a customer who bought each item several times;
- a table with one row, and an empty table, which both return nothing.

Ask whether `item` can be NULL. Here it can't. If it could, a NULL would match none of the three names, so that row would count for nothing.

The query finds the sourdough rows, then makes up to two lookups for each one. An index on `till_receipts(item, customer_id)` helps twice. It leads straight to the sourdough rows, and each lookup becomes a seek that stops at the first match. Without an index, the database may scan the table again for each sourdough row, though many build a temporary lookup table first.

A mid-level answer drops customer 23, and lists customer 21 once. A senior answer also explains what a join would do to repeat purchases, and which index the checks need.

### Check yourself

1. In step 1, why can no row pass both tests?
2. In step 2, why does customer 22 get no line?
3. In step 3, which row does `t.item <> 'croissant'` look at for customer 23, and which row should we look for?
4. In step 4, why does customer 21 have two rows before `DISTINCT`?
5. A customer bought sourdough four times and brioche five times. How many rows would a join give, and how many would `EXISTS` leave?

## Count each item per customer

Instead of searching for other rows, bring each customer's rows together. Mark each row under its item, then add up the marks for each customer.

<figure data-figure="totals"></figure>

```sql
SELECT customer_id
FROM till_receipts
GROUP BY customer_id
HAVING SUM(item = 'sourdough') > 0
   AND SUM(item = 'brioche') > 0
   AND SUM(item = 'croissant') = 0
ORDER BY customer_id;
```

No `DISTINCT` is needed, because each group gives one row. In a database where a test can't be added up, write `SUM(CASE WHEN item = 'sourdough' THEN 1 ELSE 0 END)`.

The three totals can look like more work than needed. Watch what a single count does.

<figure data-figure="how-many"></figure>

Adding `WHERE item <> 'croissant'` before the grouping doesn't help. It hides customer 23's croissant, so that customer counts two items and gets in.

This query reads the table once and never searches it again. Choose it when most customers bought sourdough, or when the rule needs amounts, such as at least two brioches. The first query does better when sourdough is rare and there is an index, since it reads only a few customers' rows.
