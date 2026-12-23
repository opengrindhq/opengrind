We follow four sessions and four ads. They all fall on one evening, so the pictures show only the hours and minutes of each time.

<figure data-figure="evening"></figure>

The word "no" makes this hard. It is about all of a viewer's ads at once, while `WHERE` looks at one row at a time.

## No matching ad for the same viewer

### Step 1: when does an ad count?

Start small, with one session. An ad counts against it only if two things are true. The ad was shown to the same viewer, and its time is inside the session.

<figure data-figure="one-session"></figure>

`BETWEEN` includes both ends, which is the rule we were given. The times are text, but they all have the form `YYYY-MM-DD HH:MM:SS`. In that form, text order is time order, so the comparison works.

We can now judge one ad. The question asks for sessions with no such ad.

### Step 2: why a join is not enough

A common first try joins each session to its viewer's ads. Then it keeps the rows whose ad is outside: `WHERE a.shown_at NOT BETWEEN s.started_at AND s.ended_at`.

<figure data-figure="row-by-row"></figure>

That query answers a different question: which sessions have some ad outside them? We need to ask about each session, not about each ad.

### Step 3: keep the sessions that find nothing

So we take the sessions one at a time. For each, a subquery searches the ads with the two tests from step 1:

```sql
SELECT 1
FROM ad_impressions a
WHERE a.viewer_id = s.viewer_id
  AND a.shown_at BETWEEN s.started_at AND s.ended_at
```

Here `s` is the session being checked. A subquery that uses a column of the outer row like this is called a correlated subquery. It selects a plain `1`, because only the existence of a row matters.

`EXISTS` is true when the subquery finds at least one row. `NOT EXISTS` is the opposite.

<figure data-figure="nothing-found"></figure>

Each session is checked once, so it appears at most once, and no `DISTINCT` is needed.

### Step 4: both tests matter

Each of the two tests is easy to get wrong. The picture runs the same search twice more, with one test changed each time.

<figure data-figure="missing-test"></figure>

### The whole query

```sql
SELECT s.session_id
FROM playback_sessions s
WHERE NOT EXISTS (
  SELECT 1
  FROM ad_impressions a
  WHERE a.viewer_id = s.viewer_id
    AND a.shown_at BETWEEN s.started_at AND s.ended_at
);
```

Keeping the rows that have no match in another table is called an anti-join.

### In the interview

Say first that the answer is decided for each session, over all of its viewer's ads. Confirm that an ad at the exact start or end counts. Then write the search.

Test it on small tables:

- an ad at the exact start, one at the exact end, and one a second later;
- another viewer's ad during the session;
- a viewer with no ads;
- a viewer with ads both inside and outside one session;
- a table where every session has an ad, which must return nothing.

No column here can be NULL, so there is no NULL case to test.

The query reads each session once and searches the ads for it. An index on `ad_impressions(viewer_id, shown_at)` takes the database straight to that viewer's first ad at or after the start. It can stop at the first match. Without an index, it may read the whole ad table again for each session.

A mid-level answer keeps session 4, drops session 1, and says why the join fails. A senior answer also explains why the index starts with `viewer_id`: that column is matched exactly, and the time is a range within it.

### Check yourself

1. In step 1, which ad is inside session 3's times but does not count, and why?
2. In step 2, which row lets session 1 through, and where is session 4 lost?
3. In step 3, why does session 4 stay, though its viewer has no row in `ad_impressions`?
4. In step 4, which session changes when `BETWEEN` becomes `>` and `<`, and which way?

## Outer join and keep the unmatched sessions

A join can do the same check. A `LEFT JOIN` keeps every session, even when no ad attaches to it. Put both tests in `ON`, so only ads that count are attached, and keep the sessions left empty.

<figure data-figure="empty-ads"></figure>

```sql
SELECT s.session_id
FROM playback_sessions s
LEFT JOIN ad_impressions a
  ON a.viewer_id = s.viewer_id
 AND a.shown_at BETWEEN s.started_at AND s.ended_at
WHERE a.impression_id IS NULL;
```

`ON` picks which ads attach to a session. `WHERE` picks which joined rows stay. A session with several ads inside gets several rows, and all of them go. A session with none gets exactly one row, so nothing repeats.

It returns the same rows. Prefer `NOT EXISTS`: it reads like the question, and it can stop at the first ad. The join is better when the result must also list the ads inside each session. Then you drop the `WHERE` and keep the same join.
