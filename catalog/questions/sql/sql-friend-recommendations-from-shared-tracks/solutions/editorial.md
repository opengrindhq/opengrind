A music app wants to suggest new friends. Two members are a good match when they share at least three tracks and are not friends yet. They share a track when both played it on the same day.

This busier version of the example is the one we follow. It has three members, twelve plays and one friendship.

<figure data-figure="plays"></figure>

The hard part is deciding what to count. The table holds plays, but the rule is about tracks.

## Shared tracks on a shared day, counted per pair

### Read it by hand first

Before writing a query, let's find the shared tracks by eye. Then we know which counts to expect.

<figure data-figure="by-hand"></figure>

Members 1 and 2 qualify, and members 1 and 3 do not. Members 2 and 3 share tracks 10, 12 and 13, but they are already friends.

### Step 1: match the plays

Both plays of a match sit in the same table. So we join `track_plays` to itself: we read it twice, under the names `a` and `b`. Three things must hold for a row of `a` and a row of `b` to match:

- the same track, `b.track_id = a.track_id`
- the same day, `b.played_on = a.played_on`
- different members, `b.member_id <> a.member_id`

<figure data-figure="match"></figure>

Leave out the day, and members 1 and 3 would share track 11 as well. That would make three, and they would be recommended by mistake.

The last test is easy to forget. Both copies hold everyone's plays, so without it each play also matches itself.

<figure data-figure="itself"></figure>

Anyone with three different tracks would then be recommended to themselves.

### Step 2: count tracks, not plays

After the join, a row stands for two matching plays. Members 1 and 3 have three of these rows, and yet only two tracks. A plain count of the rows would let them in.

So we keep one row for each pair and track with `SELECT DISTINCT`. The day is not in that list. A track the pair shared on two days therefore also becomes one row.

<figure data-figure="count"></figure>

`GROUP BY` makes one group for each pair, and `HAVING COUNT(*) >= 3` keeps the groups with three tracks or more. `HAVING` is a filter that runs after the grouping, so it can test a count.

### A wrong turn: counting for each day

The day matters in the join, so it is tempting to keep it in the grouping too.

<figure data-figure="per-day"></figure>

Grouping by the day asks for three tracks on one day. The task only asks that, for each track, there is some day when both played it.

### Step 3: leave out friends

Two pairs have enough tracks, and one of them is already friends. The join gives every pair in both orders, but `buddy_links` stores a friendship once, in either order.

<figure data-figure="friends"></figure>

`NOT EXISTS` keeps a pair only when the query inside it finds no row. That inner query looks for the pair in one order, or in the other. We don't need to add the mirrored rows ourselves, because the join already made them.

### The whole query

Each `WITH` part gives a name to one step's rows.

```sql
WITH shared AS (
  SELECT DISTINCT a.member_id AS member_id,
         b.member_id AS suggested_member_id,
         a.track_id AS track_id
  FROM track_plays a
  JOIN track_plays b
    ON b.track_id = a.track_id
   AND b.played_on = a.played_on
   AND b.member_id <> a.member_id
),
qualifying AS (
  SELECT member_id, suggested_member_id
  FROM shared
  GROUP BY member_id, suggested_member_id
  HAVING COUNT(*) >= 3
)
SELECT q.member_id, q.suggested_member_id
FROM qualifying q
WHERE NOT EXISTS (
  SELECT 1 FROM buddy_links l
  WHERE (l.member_a = q.member_id AND l.member_b = q.suggested_member_id)
     OR (l.member_a = q.suggested_member_id AND l.member_b = q.member_id)
);
```

You can also skip the `DISTINCT` step and write `HAVING COUNT(DISTINCT a.track_id) >= 3` right after the join. It gives the same pairs.

### In the interview

Say first what one shared track is: the same track, played by both on the same day, counted once. Then ask how a friendship is stored, and whether each pair should come back in both orders.

Test small tables by hand. Try a track played three times, three tracks on three different days, and a track the two played on different days. Then try a friendship stored with the larger id first, and an empty table. No column can be NULL here, so NULL needs no test.

The join is the costly part. An index on `track_plays(track_id, played_on, member_id)` lets the database find all the plays of one track on one day together. A hit song is still slow, because every listener matches every other listener of that day.

At mid level, count tracks and check both orders. At senior level, also remove repeated plays before the join, so they don't multiply. Then say what you would do about a hit song, such as leaving out tracks that nearly everyone plays.

### Check yourself

1. In step 1, why does track 11 give no row for members 1 and 3?
2. In step 1, what would the result hold if the two members could be the same?
3. In step 2, members 1 and 3 have three rows after the join. Why are they not recommended?
4. Why are members 1 and 2 lost when we group by the day as well?
5. In step 3, which row is wrongly kept when only one order is checked, and why?
