Students flag notes on a school noticeboard, and moderators remove some of them. For each day, we want the share of that day's spam-flagged notes that were removed that day or later. The answer is the average of those shares.

Take one week with seven flags and four removals. `post_id` names the note, and the pictures write 1 September as 09-01.

<figure data-figure="the-board"></figure>

The question is hard because neither table counts what we need. A note can have two flags on one day, and two removals. We must count notes.

## Distinct spam notes per day, then average the shares

### Step 1: one row for each note on each day

Only spam flags count, so `WHERE reason = 'spam'` comes first. What is left can still name the same note twice on one day. `SELECT DISTINCT post_id, flagged_on` keeps each pair of note and day once.

<figure data-figure="one-row-a-note"></figure>

The pair matters. `DISTINCT` on the note alone would give note 11 one row, though it was flagged on two days.

We call this result `spam`, in a `WITH`, a named step the rest of the query can read.

### Step 2: was it removed on that day or later?

Each row of `spam` now needs a yes or a no. `EXISTS` gives one: it is true when the query inside it finds at least one row. The query inside looks for a removal of the same note, dated on or after the flag day.

<figure data-figure="was-it-removed"></figure>

A `CASE` turns the yes into 1 and the no into 0, so that we can add them up. The days are text, written as year, month and day. Text in that form sorts in date order, so `>=` compares the days correctly.

### Step 3: see why the test needs each part

It is easy to write a test that is almost right. Here are three, on the same five rows.

<figure data-figure="three-wrong-tests"></figure>

The last one is what a join does. Joining `spam` to the removals gives a row for each match, so note 10 would have two rows. `EXISTS` never adds a row.

### Step 4: one share for each day

Now `GROUP BY flagged_on` puts each day's notes together. `COUNT(*)` counts the notes, and `SUM` adds the ones. The share is the second divided by the first, times 100.

<figure data-figure="share-of-a-day"></figure>

We write `100.0`, not `100`, because SQLite cuts a division of two whole numbers down to a whole number. The picture shows two decimals. The query keeps the full share, since only the average is rounded.

### Step 5: average the shares

One row for each day is left, and `AVG` takes the average of its shares.

<figure data-figure="average-the-days"></figure>

If no day has a spam flag, `AVG` has no rows to read. It still returns one row, and that row holds NULL, which is what the task asks for.

Two other averages look just as reasonable.

<figure data-figure="two-wrong-averages"></figure>

The first gives every note the same weight, but the task gives every day the same weight. The second lets in a day that has no share at all, since zero of zero notes is not 0%.

### The whole query

Each named step does one job: `spam` picks the notes, `daily` counts them, and `shares` divides.

```sql
WITH spam AS (
  SELECT DISTINCT post_id, flagged_on
  FROM board_flags
  WHERE reason = 'spam'
),
daily AS (
  SELECT s.flagged_on AS day,
         COUNT(*) AS flagged_posts,
         SUM(CASE WHEN EXISTS (
               SELECT 1 FROM board_takedowns t
               WHERE t.post_id = s.post_id AND t.taken_down_on >= s.flagged_on)
             THEN 1 ELSE 0 END) AS removed_posts
  FROM spam s
  GROUP BY s.flagged_on
),
shares AS (
  SELECT 100.0 * removed_posts / flagged_posts AS removed_pct
  FROM daily
)
SELECT ROUND(AVG(removed_pct), 2) AS avg_removed_pct
FROM shares;
```

### In the interview

Say first what you count: a note, once for each day it was flagged as spam. Then say what you average: the days, each with the same weight. Ask whether a removal on the flag day counts, and one from before it.

Test small tables by hand: a note flagged twice in a day, a note removed twice, a removal before the flag, a day with only abuse flags, and no flags at all. No column here can be NULL, so the only NULL is the answer when no day takes part.

The query scans the flags once, then sorts or hashes the spam rows for `DISTINCT` and again for `GROUP BY`. It looks for a removal once for each row of `spam`. An index on `board_takedowns(post_id, taken_down_on)` finds the note and then the date directly. Without one, each check may read the whole removals table.

At mid level, count each note once and average the days. At senior level, also explain why a join can count a note twice, and name another way to test a removal. A note has a removal on or after the flag exactly when its latest removal is on or after the flag. So `MAX(taken_down_on)` for each note gives one row a note, which is safe to join. It must be a `LEFT JOIN`, or a note that was never removed drops out of its day.

### Check yourself

1. In step 1, why does note 10 have one row for 1 September, while note 11 has two rows in all?
2. In step 2, how can one removal of note 11 give a 1 on one day and a 0 on another?
3. In step 3, which wrong test gives note 12 a 1, and what did it leave out?
4. In step 4, what would the share of 1 September be if every flag counted?
5. In step 5, why is the answer not 3 removed notes out of 5?
