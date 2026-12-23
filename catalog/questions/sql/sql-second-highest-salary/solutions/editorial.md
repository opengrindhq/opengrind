A ferry company keeps one row for each deckhand, with their hourly rate. We want the second-highest rate.

Take five deckhands. Two share the top rate, and two share the next one.

<figure data-figure="meet"></figure>

Two things make this hard. A shared rate must take one place, not two. And when there is no second place, we must still return a row.

## Skip the top amount and take the next

### Step 1: sort and skip a row

The short way to a second value is to sort, skip one row and take the next. `ORDER BY hourly_rate DESC` sorts from high to low. `OFFSET 1` skips one row, and `LIMIT 1` keeps one. Run it on the deckhands as they are.

<figure data-figure="skip-person"></figure>

It returns the top rate again. Each row is a person, so skipping one row skips one person. We want to skip everyone on the top rate.

### Step 2: keep each amount once

`DISTINCT` removes repeated rows from a result. We select only `hourly_rate`, so it leaves one row for each different amount. The database does this before it skips any row, and the amounts are still sorted from high to low.

<figure data-figure="skip-amount"></figure>

Now one row is one place, and skipping one row skips the whole top rate. It no longer matters how many deckhands share a rate, at the top or in second place.

### Step 3: return a row when nothing is left

The list may hold only one amount. That happens with a single deckhand, or when everyone is paid the same.

<figure data-figure="nothing-left"></figure>

A query in brackets that stands for one value is called a scalar subquery. When it finds a rate, its value is that rate, so our earlier answer does not change. When it finds no row, its value is `NULL`. The outer `SELECT` has no `FROM`, so it always makes exactly one row. An empty table works the same way: the list has no rows, and the answer is `NULL`.

### The whole query

```sql
SELECT (
  SELECT DISTINCT hourly_rate
  FROM deckhands
  ORDER BY hourly_rate DESC
  LIMIT 1 OFFSET 1
) AS second_rate;
```

The inner query is steps 1 and 2. The outer `SELECT` is step 3, and it also names the column.

### In the interview

Say first that a place is an amount, so deckhands on one rate share a place. Then ask what to return when there is no second amount.

Test it on small tables:

- two deckhands on the top rate;
- several deckhands on the second rate;
- one deckhand, and a table where everyone is paid the same: both give `NULL`;
- an empty table, which also gives one row with `NULL`.

No rate is `NULL` here. If one could be, add `WHERE hourly_rate IS NOT NULL`. `DISTINCT` keeps `NULL` as a value of its own, and some databases, such as PostgreSQL, sort it first when the order is descending. It would then take first place.

Without an index, the query reads every row to find the different rates, then sorts them. With an index on `hourly_rate`, the database reads the rates from the top. It stops at the second different one, after passing every deckhand on the top rate.

A mid-level answer handles the tie and the missing second place. A senior answer also says what the index changes, and knows a version that avoids passing the ties. That version takes the highest rate below the highest: `SELECT MAX(hourly_rate) FROM deckhands WHERE hourly_rate < (SELECT MAX(hourly_rate) FROM deckhands)`. With the index, each `MAX` is one quick lookup. It is harder to change to the third or tenth rate.

### Check yourself

1. In step 1, why does the query return the top rate?
2. In step 2, why does it not matter that two deckhands share the second rate?
3. In step 3, how many rows does the inner query return when everyone is paid the same, and how many does the outer one return?
4. What would you change to get the third-highest rate?

## Rank the different rates, keep rank two

A window function adds a value to each row from the other rows, and keeps every row. Here it gives each deckhand a place. `RANK` and `DENSE_RANK` both give equal rates the same place, but only one of them is right after a tie.

<figure data-figure="numbered"></figure>

`WHERE` runs before window functions, so it can't see the place in the same query. We work out the places in a subquery and filter outside it. `MAX` with no `GROUP BY` always returns one row, so a missing second place gives `NULL` without more work.

<figure data-figure="keep-second"></figure>

```sql
SELECT MAX(place_rate) AS second_rate
FROM (
  SELECT hourly_rate AS place_rate,
         DENSE_RANK() OVER (ORDER BY hourly_rate DESC) AS place
  FROM deckhands
) ranked
WHERE place = 2;
```

Choose it when you also need the people: drop the `MAX`, select the name, and every deckhand in second place comes back. It also extends to a second place inside each team, with `PARTITION BY`. For one number it does more work, because it gives a place to rows we don't need.
