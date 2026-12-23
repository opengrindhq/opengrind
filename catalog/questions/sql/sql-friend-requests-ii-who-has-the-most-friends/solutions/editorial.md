An allotment's members swap seeds. We want whoever took part in the most swaps, whether they gave the seeds or got them.

Take four swaps between three members: Ida, Jon and Lea.

<figure data-figure="meet"></figure>

The question is hard because a member's name can sit in either column. No single column holds the whole count.

## Count both sides, keep the largest

### Step 1: one column is not enough

The tempting start is to group by `sender_name` and count. Follow what that does to Ida and Jon.

<figure data-figure="one-side"></figure>

Half of every swap was never read. Grouping by `receiver_name` alone fails the same way: Lea has no row, and Ida's count is too small to tie with Jon's.

### Step 2: put every name in one list

`GROUP BY` can gather equal names only when they are in one column. So we read the table twice, once for each name column, and stack the results.

<figure data-figure="stack"></figure>

The stacked column takes its name from the first `SELECT`, so it is called `member`. The two names in a swap always differ, so no swap counts twice for anyone.

### Step 3: count the names

A name now appears once for each swap the member took part in. Counting swaps has become counting rows.

<figure data-figure="count-names"></figure>

The word `ALL` matters here. Plain `UNION` keeps each different name once, so a member's second and third swaps vanish from the list.

<figure data-figure="drop-repeats"></figure>

### Step 4: keep everyone at the top

We have the right counts, and need the members with the largest one. Sorting them and taking the first row looks like enough.

<figure data-figure="one-row"></figure>

A limit fixes how many rows come back. We don't know how many members tie, so the count must decide who stays. So we find the largest count first, then compare every member with it.

<figure data-figure="largest"></figure>

### The whole query

`WITH` names a result so that a later step can read it like a table. We name the list of names `appearances`, and the counts `counts`. The last `SELECT` reads `counts` twice: once for its rows, and once for the largest.

```sql
WITH appearances AS (
  SELECT sender_name AS member FROM seed_swaps
  UNION ALL
  SELECT receiver_name FROM seed_swaps
),
counts AS (
  SELECT member, COUNT(*) AS swap_count
  FROM appearances
  GROUP BY member
)
SELECT member, swap_count
FROM counts
WHERE swap_count = (SELECT MAX(swap_count) FROM counts);
```

An empty table has no names, so `counts` has no rows and nothing comes back. That is what the question asks for.

### In the interview

Say first that a swap counts for both of its members, so both columns must be read. Then ask what to return when members tie. Those two points decide the whole query.

Test small tables by hand. Try a member who only receives, the same pair swapping several times, and a tie at the top. Then try one swap, where both members come back, and an empty table. The name columns are never NULL here. If they could be, the NULLs would form a group of their own, so filter them out before counting.

The query reads the swaps twice, once for each column, and the list has two names for each swap. So the work grows in step with the table. An index on each name column gives the database less to read, but it still reads every entry.

At mid level, get `UNION ALL` and the tie right, and explain both. At senior level, also discuss a table with billions of swaps. You could keep a running count for each member, and update two counts when a swap arrives.

### Check yourself

1. In step 1, why does Jon have no row at all, while Ida has a row with the wrong count?
2. In step 2, how many names does the list hold for each swap, and why?
3. In step 3, what does every member's count become with plain `UNION`?
4. In step 4, why can a limit of one row lose a member, when comparing with the largest count can't?

## Rank the counts and keep first place

The list of names and the counts stay the same. Only the last step changes: a window function gives each count a place, and we keep first place. `RANK` gives equal counts the same place, which `ROW_NUMBER` does not.

<figure data-figure="places"></figure>

A window function can't be used in the `WHERE` of its own `SELECT`. So the places get a named step too, called `ranked`, and the last `SELECT` filters it.

```sql
WITH appearances AS (
  SELECT sender_name AS member FROM seed_swaps
  UNION ALL
  SELECT receiver_name FROM seed_swaps
),
counts AS (
  SELECT member, COUNT(*) AS swap_count
  FROM appearances
  GROUP BY member
),
ranked AS (
  SELECT member, swap_count,
         RANK() OVER (ORDER BY swap_count DESC) AS place
  FROM counts
)
SELECT member, swap_count
FROM ranked
WHERE place = 1;
```

This beats the first query when the question grows, such as the members in the top three places. For the top place alone, comparing with the largest count is shorter, and it doesn't have to sort the counts.
