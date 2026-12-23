A streaming service keeps one row for each watch session. A viewer here is one account. We want every viewer who was logged in from two IP addresses at the same moment.

Here is one evening, with four viewers and two addresses. The pictures show only hours and minutes, since every session falls on one day and on a whole minute.

<figure data-figure="evening"></figure>

On the clock the answer is easy to see. A query has no clock, only four times: two for each session. The hard part is turning "at the same moment" into a test on those four times.

## Self-join on overlapping sessions

### Put two sessions on one row

`WHERE` looks at one row at a time, and the two sessions we must compare sit on two rows. A self-join brings them together: the query reads the same table twice, under the names `a` and `b`, and matches the rows by `viewer_id`.

The picture uses two of the viewers to keep it small.

<figure data-figure="pair-up"></figure>

### Find the pairs that share a moment

It is easier to say when two sessions do not overlap. That happens in only two ways: `a` closes before `b` opens, or `b` closes before `a` opens. If neither is true, they share a moment.

So we need two tests, one to rule out each way. The picture leaves out the rows where a session meets itself, and comes back to them later.

<figure data-figure="share-a-moment"></figure>

These two tests cover every shape of overlap. A short session inside a long one passes too, since each still opens before the other closes.

The times are stored as text. In the form `YYYY-MM-DD HH:MM:SS` the biggest unit comes first and every part has a fixed width. Text order is then time order, so we can compare the columns as they are.

### Count the second they share

One question is left about the tests: `<` or `<=`? The task says that a session ending at the second another starts does overlap it.

<figure data-figure="same-second"></figure>

### Ask for two addresses

We have not used the address yet. Here are the other two viewers, with the rows that pass both time tests.

<figure data-figure="two-addresses"></figure>

The address test compares the two sessions of a pair, so it belongs in the join, beside the time tests.

### List each viewer once

Two time tests and the address test leave these rows, for all four viewers.

<figure data-figure="once"></figure>

Here is the whole query.

```sql
SELECT DISTINCT a.viewer_id AS flagged_viewer
FROM watch_sessions a
JOIN watch_sessions b
  ON b.viewer_id = a.viewer_id
 AND b.device_ip <> a.device_ip
 AND a.opened_at <= b.closed_at
 AND b.opened_at <= a.closed_at;
```

### In the interview

Say first when two sessions do not overlap: one closes before the other opens. Then turn it round into the two tests. Ask whether sessions that meet at one second count, because that decides between `<` and `<=`.

Test it on small tables:

- two sessions that meet at one second, and two that miss by a second;
- a short session inside a long one;
- two overlapping sessions on one address;
- an account with several overlapping pairs;
- an account with one session, and an empty table.

No column is `NULL` here. If `closed_at` could be `NULL` for a session still open, the test that reads it would be `NULL` too. The pair would drop out without an error.

The join compares each session with every session of the same account. An index on `viewer_id` finds those without scanning the whole table for each session. An account with many sessions still costs a lot, because its pairs grow with the square of its sessions.

A mid-level answer gets both tests right, with `<=`, and returns each account once. A senior answer also explains why two tests are enough, says how the pairs grow, and offers the next approach.

### Check yourself

- In the joined rows, which rows hold the same session twice, and which test removes them?
- Which of the two time tests does viewer 24 pass, and in which row?
- Which viewer is lost if we write `<` in place of `<=`?
- Why does asking for two different ids not remove viewer 22?
- Why does each flagged viewer have at least two rows before `DISTINCT`?

## Keep sessions with a clashing partner

Call another session a partner when it belongs to the same viewer, shares a moment and has another address. The join lists every partner of every session, and we then throw most of those rows away. We only need to know whether a session has a partner at all. `EXISTS` asks just that: it is true as soon as its subquery finds one row.

This picture takes a viewer with more sessions, where the difference shows.

<figure data-figure="any-partner"></figure>

```sql
SELECT DISTINCT a.viewer_id AS flagged_viewer
FROM watch_sessions a
WHERE EXISTS (
  SELECT 1
  FROM watch_sessions b
  WHERE b.viewer_id = a.viewer_id
    AND b.device_ip <> a.device_ip
    AND a.opened_at <= b.closed_at
    AND b.opened_at <= a.closed_at
);
```

The four conditions are the same. `DISTINCT` is still needed, because both sessions of a pair pass and they belong to one viewer.

It beats the join when accounts have many overlapping sessions, since each search can stop early and fewer rows reach `DISTINCT`. An account that never overlaps costs the same either way: every search runs to the end.
