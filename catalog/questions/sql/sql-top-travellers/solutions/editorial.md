A transport card scheme keeps its pass holders in one table and their journeys in another. We want one row for each holder, with the total distance they travelled.

Take four holders and four journeys. Follow the arrows from each holder to their journeys.

<figure data-figure="meet"></figure>

The question is hard because every holder needs a row of their own. Ben Ortiz has no journeys, and two different people are called Priya Nair. Both are easy to get wrong without noticing.

## Left join, group by holder id, COALESCE the sum

### Step 1: keep Ben

The names are in one table and the distances in the other, so we need a join. A join pairs a holder with a journey when both carry the same `holder_id`.

Here is the same join twice: first plain, then left.

<figure data-figure="kept-or-lost"></figure>

Nothing later in the query can bring Ben back after a plain join. So we start from `pass_holders` and use `LEFT JOIN`, which keeps every row of the table written first.

### Step 2: one group for each person

The first Priya Nair now has two rows, one for each journey. We want one row for each person. `GROUP BY` puts rows with the same key into one group, and `SUM` adds up the distances in each group.

The key matters. The answer shows names, so grouping by name is tempting. See what it does to the two Priya Nairs.

<figure data-figure="one-bucket-each"></figure>

We group by `holder_id`, because it is the one column that differs for every person. We also list `holder_name` in the `GROUP BY`, since many databases ask for every plain column you select. It splits no group further: one id has only one name.

### Step 3: show 0 for Ben

Ben has a row, but the total in it is NULL and the task asks for 0. `COALESCE(SUM(j.km), 0)` swaps a NULL for 0 and leaves every other total alone.

<figure data-figure="zero-for-none"></figure>

The rows are now right. Only their order is left.

### Step 4: settle the ties

The highest total goes first, so we sort by `total_km DESC`. That says nothing about two people with the same total. The task asks for the name and the total only, so `holder_id` drops out of the final rows.

<figure data-figure="settle-ties"></figure>

A query with no rule for ties can look right today and come back in another order tomorrow. The second sort column, `holder_name ASC`, is only used where the totals are equal. Two people with the same name and the same total give identical rows, so their order can't be seen.

### The whole query

```sql
SELECT h.holder_name AS holder_name,
       COALESCE(SUM(j.km), 0) AS total_km
FROM pass_holders h
LEFT JOIN journeys j ON j.holder_id = h.holder_id
GROUP BY h.holder_id, h.holder_name
ORDER BY total_km DESC, h.holder_name ASC;
```

### In the interview

Say first who must appear: every pass holder, with or without journeys. Then say what one row stands for: a person, not a name. Those two sentences decide the join and the grouping before you type anything.

Test four small tables by hand:

- a holder with no journeys, who must show 0 and not NULL;
- two holders with the same name;
- holders with equal totals, stored in an order that isn't by name;
- no pass holders at all, which must return no rows.

The query reads each holder and each journey once, then sorts one row for each holder. A total for everyone needs every journey, so no index avoids that work. An index on `journeys(holder_id, km)` still helps. Each holder's journeys sit together in it, and the table itself need not be read.

A mid-level answer gets the left join, the id in the grouping and the zero. A senior answer also says how the query behaves as journeys grow. One way to help is to keep a running total for each holder, updated as journeys arrive.

### Check yourself

1. In step 1, why does a plain join lose Ben, and which table must come first in the left join?
2. In step 2, whose total is the merged Priya Nair row, and which column keeps the two people apart?
3. In step 3, why does `SUM` give NULL for Ben and not 0?
4. In step 4, which rows does the second sort column affect?

## Per-holder subquery for the total

Instead of joining, go through the pass holders and ask one question for each: what do this person's journeys add up to? The subquery in brackets runs with that holder's id.

```sql
SELECT h.holder_name AS holder_name,
       (SELECT COALESCE(SUM(j.km), 0)
        FROM journeys j
        WHERE j.holder_id = h.holder_id) AS total_km
FROM pass_holders h
ORDER BY total_km DESC, h.holder_name ASC;
```

There is no join to lose Ben and no grouping to merge the two Priya Nairs. Each holder gives exactly one row. The zero is still needed, because a sum over no journeys is NULL here too.

The cost is one search of `journeys` for each holder. With an index on `journeys(holder_id)` that is fine. Without one, each search may read the whole table. Prefer this form when you need totals for only a few holders, or one extra number beside rows you already list. For every holder at once, the join reads the journeys in one go.
