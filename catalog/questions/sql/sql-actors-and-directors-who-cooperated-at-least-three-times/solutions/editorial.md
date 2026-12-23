A concert hall keeps a log. Each row is one piece that one soloist performed under one conductor, and a piece is listed only once for each such pair. We want the soloists and conductors who often work together.

Here is a small log.

<figure data-figure="meet"></figure>

The hard part is deciding whose pieces to count together. Nia and Tom have performed equally often, yet only one of them belongs in the answer.

## Count pieces per pair and keep three or more

### Step 1: count for each soloist

The answer needs a count, so the rows must be put into groups. `GROUP BY` does that: rows with the same value go into one group, and each group becomes one output row. Grouping by the soloist is the first idea most people try.

<figure data-figure="one-name"></figure>

The count for Tom mixes two conductors. There is a second warning sign: Tom's one output row has to show a conductor, but the group holds two. SQLite picks one of them without saying so. Many other databases refuse the query.

### Step 2: count for each pair

One row of the answer stands for two people. So both names must decide which group a row goes into.

<figure data-figure="two-names"></figure>

A piece is listed at most once for each pair, so counting the rows counts the pieces. Nocturne appears twice in the log, once with each soloist, and it counts once for each pair.

We now have the right counts, but pairs with too few pieces are still there.

### Step 3: keep the pairs that reach three

We need to filter on a count. `WHERE` can't do it, because it tests single rows, before any group exists. `HAVING` tests each group after the counting.

<figure data-figure="cut"></figure>

### Step 4: get the edge right

"At least three" includes three itself. A test that is off by one looks fine on many tables, and fails as soon as a pair sits on the edge.

<figure data-figure="off-by-a-piece"></figure>

So the test is `COUNT(*) >= 3`.

### The whole query

The last line sorts by soloist, then by conductor. It changes nothing here, with one row in the answer. With more rows, the order isn't promised unless we ask for it.

```sql
SELECT soloist, conductor, COUNT(*) AS pieces_together
FROM recitals
GROUP BY soloist, conductor
HAVING COUNT(*) >= 3
ORDER BY soloist, conductor;
```

### In the interview

Say first that one row of the answer is a pair, so you will group by both names. Then ask whether the same piece can be listed twice for one pair. Here it can't. If it could, you would count different titles with `COUNT(DISTINCT piece)`.

Test four small tables by hand: a pair with exactly three pieces, a pair with two, a soloist whose three pieces are split between conductors, and a table with no rows. An empty table has no groups, so the answer is empty too. No column can be NULL here. If `conductor` could be, `GROUP BY` would put a soloist's NULL rows into one group, as if NULL were a person. You would remove those rows with `WHERE` first.

The query reads the whole table once and has to bring each pair's rows together, by sorting them or with a hash table. An index on `(soloist, conductor)` already holds the rows in that order. The database can then count straight from the index, with no sort or hash table, and without reading the table itself. It still reads every index entry.

At mid level, group by both names and get the edge right. At senior level, also explain why the filter belongs in `HAVING`, and what the index saves and what it doesn't.

### Check yourself

1. In step 1, why does Tom pass, and which two groups were mixed together?
2. In step 2, what would the count for Eve be if you grouped by the conductor alone?
3. In step 3, why can't `WHERE` test the count?
4. In step 4, what does each wrong test return for this log?
