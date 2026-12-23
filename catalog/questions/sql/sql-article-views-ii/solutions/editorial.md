A museum keeps one row for each play of its audio guide. We want the visitors who played two or more different stops on the same day.

Take four visitors with ten plays between them, over two days.

<figure data-figure="meet"></figure>

By hand we fill one cell for each visitor and day, and look for a cell with two different stops. The question is hard because it is easy to merge two cells, or to count one stop twice.

## Count stops per visitor and day, then list visitors

### Step 1: group by visitor and by day

We need the stops of a visitor side by side, so grouping by visitor is the tempting start. The picture tries that first, then adds the day.

<figure data-figure="which-group"></figure>

Visitor 23 shows the problem. Their two stops were played on different days, but one group for the visitor counts them together. Once the days are merged, no later step can separate them, so the day has to be part of the group.

Each group is now one cell of the table we filled by hand. A visitor with no plays on a day has no rows for it, so there is no group and nothing to count.

### Step 2: count stops, not plays

Now we need a number for each group. A count of rows looks right until a visitor replays a stop.

<figure data-figure="which-count"></figure>

`COUNT(*)` treats visitor 22's replay as a second stop. `COUNT(DISTINCT stop_code)` counts the different codes in the group, so any number of replays still counts as one.

### Step 3: keep the good days, then list each visitor once

Call a visitor's day good if it has two or more different stops. That test uses a count, and the count exists only after the grouping. `WHERE` runs before the grouping, so the test goes in `HAVING`, which runs after it.

<figure data-figure="once-each"></figure>

`HAVING` leaves one row for each good day, so a visitor with two good days is there twice. An outer query, one that reads another query's result, groups those rows by visitor. That gives one row each. Dropping the day is safe now, because every day left has already passed the test.

### The whole query

```sql
SELECT visitor_no
FROM (
  SELECT visitor_no, played_on
  FROM audio_plays
  GROUP BY visitor_no, played_on
  HAVING COUNT(DISTINCT stop_code) > 1
)
GROUP BY visitor_no
ORDER BY visitor_no;
```

The inner query finds the good days, and the outer one lists their visitors. Some databases, such as MySQL, need a name after the closing bracket: `) AS good_days`.

You can also write it in one level. `DISTINCT` runs after `HAVING`, so `SELECT DISTINCT visitor_no` on the inner query removes the repeats too.

### In the interview

Say first what one group is: one visitor on one day. Then say that you count different stops, not plays.

Test it on small tables:

- a visitor who replays one stop on one day;
- a visitor who plays two stops on two different days;
- a visitor with two good days, who must appear once;
- an empty table, which gives no groups and so no rows.

No column can be NULL here. If `stop_code` could be, `COUNT(DISTINCT stop_code)` would skip those plays, so ask whether an unknown stop should count.

The query reads every play once. Without an index, the database sorts or hashes the plays to group them. An index on `(visitor_no, played_on, stop_code)` holds them already in group order, with the stops sorted inside each group. The database can then answer from the index alone, but it still reads every entry.

A mid-level answer groups by both columns and counts different stops. A senior answer also avoids counting: a group holds two different stops exactly when `MIN(stop_code) <> MAX(stop_code)`. That keeps two values for each group instead of a set of stops.

### Check yourself

1. In step 1, why does visitor 23 look right when we group by visitor alone, and what did the group lose?
2. In step 2, why does visitor 22 have two plays but one stop?
3. In step 3, why can't the test go in `WHERE`?
4. In step 3, why is visitor 21 there twice after `HAVING`?

## Pair plays on the same day

A day is good if it holds two plays at different stops. So we can look for such a pair directly, by joining the table to itself. One copy is called `a` and the other `b`.

<figure data-figure="pairs"></figure>

```sql
SELECT DISTINCT a.visitor_no
FROM audio_plays a
JOIN audio_plays b
  ON b.visitor_no = a.visitor_no
 AND b.played_on = a.played_on
 AND b.stop_code <> a.stop_code
ORDER BY a.visitor_no;
```

Each line of the `ON` does one job: the same visitor, the same day, another stop. Without the day, visitor 23's two stops would pair up. The different stop also keeps a play from pairing with itself.

Choose it when the result must show which two stops were played. It is slower on busy days, because every play pairs with every play at another stop. A visitor with 100 plays at 100 stops in a day gives 9,900 pairs, where the first approach has one group. It also can't be stretched easily: asking for five different stops would need five copies of the table, and the first approach changes one number.
