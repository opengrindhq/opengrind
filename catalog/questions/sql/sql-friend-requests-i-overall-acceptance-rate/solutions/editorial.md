Riders in a bike-share scheme ask each other to be buddies. We want the share of requests that were accepted, as one number.

Here are five requests and four acceptances. A pair is a sender and a receiver, in that order.

<figure data-figure="meet"></figure>

The question is hard because rows are not pairs. A pair can fill several rows, and an acceptance can name a pair that nobody requested.

## Count pairs in each table, then divide with a zero guard

### Step 1: try the row counts

The quickest idea is to divide the number of acceptance rows by the number of request rows.

<figure data-figure="count-rows"></figure>

The repeats spoil it. One pair that keeps asking changes the rate for everyone, so we have to count pairs.

### Step 2: keep one row for each pair

`SELECT DISTINCT sender_id, receiver_id` returns each different pair once. We run it on both tables, and name the results `asked` and `answered`.

<figure data-figure="to-pairs"></figure>

The number of rows in `asked` is the bottom of the rate. The top still needs work.

### Step 3: match the two lists

It is tempting to divide the size of one list by the size of the other. That never checks that an accepted pair was requested. An inner join does check: it returns a row only when a pair is in both lists.

<figure data-figure="match-pairs"></figure>

The join compares both columns, sender with sender and receiver with receiver. So a request one way is never matched by an acceptance the other way. Each list holds a pair once, so the join returns each accepted pair once.

### Step 4: divide, then round

Now we have two counts, the accepted pairs and the requested pairs. In SQLite, and in several other databases, dividing two whole numbers gives a whole number.

<figure data-figure="divide"></figure>

`1.0 * n_accepted / n_asked` keeps the fraction, and `ROUND(..., 2)` cuts it to two places. Round once, at the end.

### Step 5: handle no requests at all

One case is left. With no requests, the bottom of the rate is zero.

<figure data-figure="nobody-asked"></figure>

The task wants 0 here, so we test the count before we divide.

### The whole query

`asked` and `answered` hold the pairs, `counts` holds the two numbers, and the last `SELECT` divides them safely.

```sql
WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
),
counts AS (
  SELECT (SELECT COUNT(*) FROM asked) AS n_asked,
         (SELECT COUNT(*)
          FROM asked a
          JOIN answered t ON t.sender_id = a.sender_id AND t.receiver_id = a.receiver_id) AS n_accepted
)
SELECT ROUND(CASE WHEN n_asked = 0 THEN 0.0 ELSE 1.0 * n_accepted / n_asked END, 2) AS accept_rate
FROM counts;
```

### In the interview

Say first that you are counting pairs, not rows, and that the order inside a pair matters. Then ask what an acceptance with no request should do, and what to return when nobody asked anyone.

Test small tables by hand: a pair requested three times, a pair accepted twice, an acceptance nobody requested, and no requests at all. Also try a request one way with an acceptance the other way. The id columns are never NULL here. If they could be, a NULL would match nothing in the join, so that pair could never count as accepted.

The query scans each table once to find the distinct pairs, then joins the two lists. An index on `(sender_id, receiver_id)` in each table lets the database read the pairs in order, without sorting them or building a hash table.

At mid level, get the distinct pairs, the join and the zero test right. At senior level, also explain why dividing the two list sizes is wrong, and how you would keep the rate up to date without reading every row again.

### Check yourself

1. In step 1, why does one pair that asks again and again change the rate?
2. In step 2, what does `DISTINCT` compare: one column, or both together?
3. In step 3, which pair hides that one request was never answered, when we compare only the list sizes?
4. In step 4, what does the division give without `1.0`, and why?
5. In step 5, what comes back if you divide without the test?

## Average a yes or no flag over the requested pairs

We can also give each requested pair a mark: 1 if it was accepted, 0 if not. The average of the marks is the rate.

<figure data-figure="flags"></figure>

`asked` must be on the left of the join, because it decides which pairs count. A pair nobody requested never enters the result.

```sql
WITH asked AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_requests
),
answered AS (
  SELECT DISTINCT sender_id, receiver_id FROM buddy_acceptances
)
SELECT COALESCE(ROUND(AVG(CASE WHEN answered.sender_id IS NULL THEN 0.0 ELSE 1.0 END), 2), 0.0) AS accept_rate
FROM asked
LEFT JOIN answered
  ON answered.sender_id = asked.sender_id AND answered.receiver_id = asked.receiver_id;
```

With no requests there are no marks, and the average of nothing is NULL. `COALESCE` turns that NULL into 0. The marks are written `1.0` and `0.0`, because some databases average whole numbers to a whole number.

This version is shorter, and it extends easily: add a `GROUP BY` to get a rate for each month or each sender. The first version is easier to check, because you can look at each count alone.
