A rehearsal studio sends musicians requests to hold a slot. Each request ends as confirmed, declined or timed out. We want each musician's confirmed share: confirmed requests divided by all their requests.

Take three musicians. Mira has three requests, Sol has none, and Ivo has two. Each request names its musician by id.

<figure data-figure="meet"></figure>

Sol matches no request, and the arrows show it. The question is hard because Sol must still appear, with a share of 0.

## Keep every musician, count their requests

### Step 1: keep Sol

Matching musicians to requests is a join. A plain join keeps only the pairs that match, so it has one row for each request and none for Sol. A left join starts from the musicians and keeps each one. Sol gets a single row with NULL where the request would be.

<figure data-figure="kept-or-lost"></figure>

On the left, Sol is gone, and no later step can bring Sol back. A query that counts the left side's rows will never show a musician with no requests. We use the left join, so the musicians table decides who appears.

### Step 2: one bucket for each musician

The joined table has one row for each request, but we want one row for each musician. `GROUP BY` puts the rows that share a musician into one bucket, and each bucket becomes one output row.

Inside a bucket we need two numbers: the confirmed requests and all requests. For the first, a `CASE` turns each row into 1 if the outcome is confirmed and 0 otherwise. Adding those up gives the confirmed count. A comparison with NULL is never true, so Sol's row gets 0.

<figure data-figure="buckets"></figure>

The same colours follow each musician into the grouped table. For the second number we count the request ids with `COUNT(h.request_id)`. Sol's id is NULL, and `COUNT` skips NULL, so Sol's total is 0. Mira shows 2 of 3, and Ivo shows 0 of 2.

### Step 3: guard the empty bucket

Now divide the confirmed count by the total. For Sol that is 0 divided by 0, and the database gives NULL, not 0. The statement wants 0, so the NULL is a wrong answer.

<figure data-figure="zero-guard"></figure>

Ivo shows 0 because the division worked: no confirmed requests out of two. Sol shows NULL because there was nothing to divide. We check the total first, with `CASE WHEN COUNT(h.request_id) = 0 THEN 0`, and only divide otherwise. Both musicians then show 0, for different reasons.

### Step 4: round the share

Dividing one whole number by another keeps only the whole part in SQLite. Two confirmed out of three would give 0. Multiplying by `1.0` first makes the division use decimals, and `ROUND(..., 2)` cuts the result to two places, rounding half up.

<figure data-figure="rounding"></figure>

The left table is what plain division gives for Gus, Ines and Kit, whose true shares are about a third, two thirds and a sixth. The right table has the shares the statement asks for.

### The whole query

Put the steps together. The left join keeps every musician, `GROUP BY` makes the buckets, and the guarded, rounded division gives each share.

```sql
SELECT m.musician_id AS musician_id,
       m.stage_name AS stage_name,
       CASE WHEN COUNT(h.request_id) = 0 THEN 0
            ELSE ROUND(1.0 * SUM(CASE WHEN h.outcome = 'confirmed' THEN 1 ELSE 0 END)
                       / COUNT(h.request_id), 2)
       END AS confirmed_share
FROM musicians m
LEFT JOIN hold_requests h ON h.musician_id = m.musician_id
GROUP BY m.musician_id, m.stage_name
ORDER BY m.musician_id;
```

On the running example it gives every musician a row.

<figure data-figure="result"></figure>

Group by the id as well as the name, because two musicians may share a stage name. Grouping by name alone would merge them into one bucket.

### In the interview

Say first who must appear in the result, and which table decides that. Then say what a musician with no requests should show, before writing any division.

Test three small tables by hand: a musician with no requests, one whose requests all timed out, and one whose requests were all confirmed. Also try a share that does not divide evenly, such as a third. Declined and timed-out requests count in the total, so check that they do.

The query reads each musician and each request once. An index on `hold_requests(musician_id)` lets the database find a musician's requests directly, instead of scanning the whole table for each one.

At mid level, get the left join and the guard right. At senior level, also explain why the grouping key includes the id, and what changes if timed-out requests should not count at all.

### Check yourself

1. In step 1, which table decides who appears, and why does a plain join lose Sol?
2. In step 2, why does `COUNT(h.request_id)` give Sol 0 when `COUNT(*)` would give 1?
3. In step 3, why do Ivo and Sol both end at 0, and why is only one of them a division?
4. In step 4, what does the division give without `1.0`, and why?
