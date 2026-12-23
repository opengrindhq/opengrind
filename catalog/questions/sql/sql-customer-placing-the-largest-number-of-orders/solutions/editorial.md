A bakery writes down one row for each pickup. We want the buyer with the most pickups, and how many that is.

Take five pickups by three buyers: Ana, Ben and Cal.

<figure data-figure="meet"></figure>

Counting is the easy half. The hard half is the tie: Ana and Ben share the largest count, so both must come back.

## Count each buyer, keep the buyers at the largest count

### Step 1: count each buyer

The table has a row for each pickup, but the answer needs a row for each buyer. `GROUP BY buyer` puts the rows with the same name into one group, and each group becomes one row. `COUNT(*)` counts the rows in the group.

<figure data-figure="count-each"></figure>

Now every buyer has a count. But Cal is still in the list, and we want only the top.

### Step 2: see why the first line is not enough

The usual next move is `ORDER BY pickup_count DESC LIMIT 1`: sort the counts and keep the first line.

<figure data-figure="first-line"></figure>

This works when one buyer is alone at the top. With a tie it returns one of them and drops the rest, and nothing in the query says which one. `LIMIT 2` is no better, because we can't know in advance how many buyers will tie.

### Step 3: compare each count with the largest

So we don't ask who is first. We ask what the largest count is, which is one number, and then who has it.

We need the counts twice: once to find the largest, and once to test each buyer. A `WITH` clause gives the counted rows a name, `counts`, so that we write them only once. A small query inside `WHERE` then finds their `MAX`.

<figure data-figure="compare"></figure>

The test looks at every buyer, so it keeps one buyer, two or ten, however many share the top.

### Step 4: try two small tables

Two small changes to this query look harmless and are wrong. The first is counting days instead of pickups.

<figure data-figure="rows-or-days"></figure>

The second is an extra rule, that a top buyer must have more than one pickup.

<figure data-figure="one-pickup"></figure>

An empty table needs no special care. There are no groups, so there is no buyer to test and no row comes back.

### The whole query

```sql
WITH counts AS (
  SELECT buyer, COUNT(*) AS pickup_count
  FROM bakery_pickups
  GROUP BY buyer
)
SELECT buyer, pickup_count
FROM counts
WHERE pickup_count = (SELECT MAX(pickup_count) FROM counts);
```

### In the interview

Ask about ties first: "If two buyers share the largest count, do you want both?" The answer decides the query, so ask before you write any of it.

Then test small tables by hand: a tie for the top, one buyer with every pickup, a single pickup, several pickups on one day, and an empty table. Neither column can be NULL here. If `buyer` could be, `GROUP BY` would put all the NULL rows in one group, and that group could win.

The query has to read every pickup, because any row can change a count. An index on `buyer`, a sorted copy of that column, lets the database count each buyer's rows in order without sorting them. It still reads one index entry for each pickup. Finding the largest count is then cheap, since there is only one row for each buyer.

At mid level, count correctly and keep the ties. At senior level, also say what you would do if this ran all day on a huge table: keep a running count for each buyer, updated with each pickup.

### Check yourself

1. In step 1, what does one row stand for before `GROUP BY`, and what does it stand for after?
2. In step 2, which buyer does the first line lose, and why would `LIMIT 2` not fix it?
3. In step 3, what does `MAX` tell us, and what does it not tell us?
4. In step 4, why does counting days pick the wrong buyer?

## Rank the counts, keep the first place

A window function can number the counts instead. `RANK() OVER (ORDER BY COUNT(*) DESC)` runs after the grouping and gives each buyer a place, with the largest count in place 1. The choice of function matters, so here are two of them on the same rows.

<figure data-figure="places"></figure>

`RANK` keeps the tie, so it is the one we want.

A window function can't be used in `WHERE`, because `WHERE` runs before it. So we rank in an inner query and filter in the outer one.

```sql
SELECT buyer, pickup_count
FROM (
  SELECT buyer,
         COUNT(*) AS pickup_count,
         RANK() OVER (ORDER BY COUNT(*) DESC) AS place
  FROM bakery_pickups
  GROUP BY buyer
) ranked
WHERE place = 1;
```

It gives the same rows and names the counts only once. It is the better choice when the next question is "and who came second?", or when you need the top buyer of each month: group by month as well, and `PARTITION BY` the month starts the places again for each one. For the top count alone, comparing with `MAX` is simpler to read, and it doesn't sort the counts.
