A bakery runs numbered baking contests. For each contest we want the percentage of all its bakers who entered.

Take three bakers and five entries. Each entry names a baker and a contest.

<figure data-figure="meet"></figure>

A percentage is one count divided by another. The hard part is choosing the two counts: Ada's second entry must not add to the top, and Cy must not go missing from the bottom.

## Distinct entrants over the bakers count

### Step 1: count each contest's bakers

We want one row for each contest. `GROUP BY contest_id` puts the entries of one contest into one group, and each group becomes one output row. A contest with no entries has no group, so it never appears, which is what the task asks for.

Counting the rows of a group is the tempting next move. Watch contest 20, where Ada has two rows.

<figure data-figure="entrants"></figure>

`COUNT(*)` counts entries, so it gives contest 20 three. That would say all three bakers entered it. `COUNT(DISTINCT baker_id)` counts each baker once, and gives two.

### Step 2: divide by every baker

The bottom of the division is the number of all bakers. We are already reading `contest_entries`, so it is tempting to count the different bakers there. Cy isn't there.

<figure data-figure="whole"></figure>

Only `bakers` has a row for everyone. A scalar subquery, a query that returns a single value, counts them: `(SELECT COUNT(*) FROM bakers)`. It doesn't depend on the contest, so every group divides by the same number.

### Step 3: keep the fraction

Those percentages were computed with `100.0`, not `100`. Here is the same calculation with each one.

<figure data-figure="fraction"></figure>

In SQLite, a whole number divided by a whole number gives a whole number. `ROUND` can't bring back a fraction that is already gone. Starting from `100.0` makes the whole calculation decimal, and then `ROUND(..., 2)` keeps two places.

### Step 4: put the tie in order

The highest percentage goes first. Two contests here have the same one, so the order needs a second rule.

<figure data-figure="order"></figure>

`DESC` applies only to the column it follows. So we write `percentage DESC, contest_id ASC`, one direction for each column.

### The whole query

```sql
SELECT contest_id,
       ROUND(100.0 * COUNT(DISTINCT baker_id) / (SELECT COUNT(*) FROM bakers), 2) AS percentage
FROM contest_entries
GROUP BY contest_id
ORDER BY percentage DESC, contest_id ASC;
```

If both tables are empty, there are no groups. The result has no rows, and nothing is divided by zero.

### In the interview

Say the two counts before you write anything: different bakers in this contest, over all rows of `bakers`. Then ask whether a baker can enter the same contest twice, since that decides whether you need `DISTINCT`.

Test four small tables by hand: a baker with several entries in one contest, a baker with none, two contests that tie, and one entrant out of three bakers. Then say what two empty tables give. Neither table has NULLs here. If `baker_id` could be NULL, `COUNT(DISTINCT baker_id)` would skip it.

The query scans `contest_entries` once and counts `bakers` once. There is no join. An index on `contest_entries(contest_id, baker_id)` hands the rows over already grouped, with repeats next to each other, so the database doesn't have to sort them. Only the final `ORDER BY` still sorts, and it has one row for each contest.

At mid level, get both counts and the decimal division right. At senior level, also explain why the subquery runs once and not once for each contest, and what the index saves.

### Check yourself

1. In step 1, why does `COUNT(*)` give contest 20 one too many?
2. In step 2, which percentages change when Cy is left out of the total, and in which direction?
3. In step 3, why doesn't `ROUND` fix the result of `100 * 2 / 3`?
4. In step 4, what does `ORDER BY percentage DESC, contest_id DESC` do to contests 10 and 30?

## Count entrants in a CTE, cross join the total

The same two counts can each get a name first. A CTE is a named query written before the main one. Here `entrants` counts each contest's bakers, and `total` holds the number of all bakers.

<figure data-figure="one-total"></figure>

A cross join pairs every row of one table with every row of the other. The total has one row, so each contest still appears once.

```sql
WITH total AS (
  SELECT COUNT(*) AS n FROM bakers
),
entrants AS (
  SELECT contest_id, COUNT(DISTINCT baker_id) AS people
  FROM contest_entries
  GROUP BY contest_id
)
SELECT entrants.contest_id AS contest_id,
       ROUND(100.0 * entrants.people / total.n, 2) AS percentage
FROM entrants
CROSS JOIN total
ORDER BY percentage DESC, entrants.contest_id ASC;
```

It does the same work as the first query. Choose it when the result needs the two counts again, such as a column for the bakers who didn't enter. For the percentage alone, the first query is shorter.
