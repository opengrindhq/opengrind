A phone company logs its calls. We want the users who, on some day, spoke to the same person on their first call and on their last. One matching day is enough.

Take five calls over two days. The two small tables pick out one user's day that matches and one that doesn't.

<figure data-figure="call-log"></figure>

Two things make this hard. A call belongs to two users, but the table gives it only one row. And the first and last calls of a day sit on different rows, so we have to bring them together before we can compare them.

## Both sides of each call, ranked by time within each day

### Step 1: see each call from both ends

A user can be in `caller_id` on one call and in `callee_id` on the next. Reading only the caller's column goes wrong in two ways.

<figure data-figure="both-ends"></figure>

So we write each call twice. `UNION ALL` stacks the rows of one query under the rows of another and keeps them all. Every row now says: this user spoke to that other user. We no longer care who dialled.

### Step 2: split each user's calls by day

"First" and "last" need a list to be first and last in. One list for each user is not enough.

<figure data-figure="day-by-day"></figure>

The list we need belongs to one user on one day. `date(placed_at)` gives the day, because it keeps the date and drops the time.

### Step 3: find the first and the last call

A window function works out a value for each row from a list of related rows, and keeps every row. `PARTITION BY user_id, date(placed_at)` makes the lists. `ROW_NUMBER` then counts each list in the order we ask for. We count twice: `rn_first` from the earliest call and `rn_last` from the latest.

<figure data-figure="both-counts"></figure>

The order must come from `placed_at`. Call 1 has the lowest `call_id`, yet it was user 11's second call that day. No user has two calls at the same second, so each list has exactly one first call and one last call.

### Step 4: put both ends on one row

A `WHERE` looks at one row at a time. So the two values must share a row before we can compare them.

<figure data-figure="pick-ends"></figure>

This pair, a `CASE` inside a `MAX`, turns values from several rows into columns of one row. `MAX` is not looking for the largest user here. It has only one value to choose from.

### Step 5: keep the days that match

Now the test is a plain comparison.

<figure data-figure="compare"></figure>

### Step 6: list each user once

The question asks for users, not days. A user can pass on several days, and a day with a single call passes too.

<figure data-figure="once-each"></figure>

### The whole query

```sql
WITH sides AS (
  SELECT caller_id AS user_id, callee_id AS other_id, placed_at FROM call_log
  UNION ALL
  SELECT callee_id, caller_id, placed_at FROM call_log
),
ranked AS (
  SELECT user_id, other_id, date(placed_at) AS call_day,
         ROW_NUMBER() OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at ASC) AS rn_first,
         ROW_NUMBER() OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at DESC) AS rn_last
  FROM sides
),
ends AS (
  SELECT user_id, call_day,
         MAX(CASE WHEN rn_first = 1 THEN other_id END) AS first_other,
         MAX(CASE WHEN rn_last = 1 THEN other_id END) AS last_other
  FROM ranked
  GROUP BY user_id, call_day
)
SELECT DISTINCT user_id
FROM ends
WHERE first_other = last_other;
```

### In the interview

Say two things before you write anything. A call counts for both users, so each call needs two rows. And the first and last calls are found for each user on each day, not over the whole log.

Test it on small tables:

- a user who only took calls and never dialled;
- a day with one call, which must match;
- two calls either side of midnight, which fall on different days;
- calls stored out of time order;
- a table where nobody matches, and an empty one: both return no rows.

No column is NULL here. If the other user could be missing, NULL = NULL would not be true, so a day with two unknown callers would never match. Ask what should happen.

The query reads the log twice, once for each end. Then it sorts twice as many rows as there are calls, by user, day and time. An index on `(caller_id, placed_at)` and another on `(callee_id, placed_at)` make it fast to fetch one user's calls. For all users at once, the whole log is still read.

A mid-level answer sees both ends of each call, splits by day and keeps one-call days. A senior answer also says what the sort costs as the log grows. Past days never change, so their matches can be worked out once and stored.

### Check yourself

1. In step 1, why is user 12 lost and user 14 let in when we read only the caller's column?
2. In step 2, on which day does user 11 match, and why does the whole log hide it?
3. In step 3, what are both counts on a day with one call?
4. In step 4, why does `MAX` return the right user and not simply the largest?
5. In step 6, which user would be lost if we asked for two calls a day?

## First and last value over the whole day

This is another way to do steps 3 and 4. It gets both values without the two counts, the `CASE` or the `GROUP BY`. `FIRST_VALUE` and `LAST_VALUE` read a column from the first and last rows they can see. The stacked list and the partition stay the same.

There is one trap: how far they can see. The rows a window function can see from the current row are called its frame. With an `ORDER BY`, the default frame starts at the day's first row and ends at the current one. So `LAST_VALUE` returns the current row's own value.

<figure data-figure="whole-frame"></figure>

So we write the frame out in full. `UNBOUNDED PRECEDING` means back to the first row of the day, and `UNBOUNDED FOLLOWING` means on to the last.

```sql
WITH sides AS (
  SELECT caller_id AS user_id, callee_id AS other_id, placed_at FROM call_log
  UNION ALL
  SELECT callee_id, caller_id, placed_at FROM call_log
),
picks AS (
  SELECT user_id,
         FIRST_VALUE(other_id) OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at
           ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS first_other,
         LAST_VALUE(other_id) OVER (PARTITION BY user_id, date(placed_at) ORDER BY placed_at
           ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) AS last_other
  FROM sides
)
SELECT DISTINCT user_id
FROM picks
WHERE first_other = last_other;
```

Both values are now on every row, so each match shows up once per call and `DISTINCT` must stay. This query is shorter, and it needs one sort order instead of two. The first approach is safer if you can't recall the frame, because forgetting it here gives a wrong answer and no error.
