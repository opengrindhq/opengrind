A film society has members, films, and the scores that members gave to films. We want two names back: the member who gave the most scores, and the film with the best February average.

<figure data-figure="three-tables"></figure>

The two halves look alike, but they use different scores. Every score counts for the member. Only February's scores count for the film. In both halves a tie must still give one name.

## Two single picks, stacked

### Count each member's scores

Start with the member. We join `scores` to `members` on `member_id`, so each score gets its member's name. Then `GROUP BY` puts each member's scores in one group, and `COUNT(*)` counts them.

Two members can have the same count, so sorting by the count is not enough. We add the name as a second sort key. It only decides between members whose counts are equal. Then `LIMIT 1` keeps the first row.

<figure data-figure="most-scores"></figure>

Without the second key, the database could put either of the two first.

### Keep only February for the film

Now the film. Before we average anything, we drop the scores from other months. The dates are text, such as '2026-02-03'. In SQLite, `strftime('%m', scored_on)` gives the month as two digits, and February is '02'.

<figure data-figure="february-only"></figure>

The year is not checked, because the question says February of any year. This filter sits in the film's half only.

### Average each film

The rest has the same shape as the member's half: group, sort with a second key, keep one row. This time the group is a film, and `AVG(stars)` takes the place of the count. The query groups by `film_id` and joins `films` for the titles afterwards. The pictures show the titles from the start, so the rows are easier to read.

<figure data-figure="best-average"></figure>

Sort by the average itself, not a rounded one. Rounding can make two different averages look equal, and then the title would decide wrongly. The picture shows two decimals only to fit.

### Give each half its own dates

It is tempting to filter February once, at the start, and work out both halves from what is left. It is just as easy to forget the filter. Each slip gets a different half wrong.

<figure data-figure="one-rule"></figure>

So each half reads `scores` for itself, with its own rule. We write each one in a `WITH`, a named query that the final query can read.

### Stack the two rows

Each half now gives one row with one column, `pick`. `UNION ALL` puts the rows of one query under the rows of another.

<figure data-figure="stack"></figure>

`UNION` without `ALL` also stacks, and here it would give the same two rows. But it removes repeats too. Nothing stops a film from having a member's name.

<figure data-figure="same-words"></figure>

### When February is empty

A society may have scores but none in February. The question then wants the member alone.

<figure data-figure="quiet-february"></figure>

With no scores at all, both halves give no row, and the answer is empty.

### The whole query

```sql
WITH member_counts AS (
  SELECT m.member_name AS name, COUNT(*) AS n
  FROM scores s
  JOIN members m ON m.member_id = s.member_id
  GROUP BY m.member_id, m.member_name
),
top_member AS (
  SELECT name AS pick
  FROM member_counts
  ORDER BY n DESC, name ASC
  LIMIT 1
),
february AS (
  SELECT film_id, AVG(stars) AS avg_stars
  FROM scores
  WHERE strftime('%m', scored_on) = '02'
  GROUP BY film_id
),
top_film AS (
  SELECT f.film_title AS pick
  FROM february
  JOIN films f ON f.film_id = february.film_id
  ORDER BY february.avg_stars DESC, f.film_title ASC
  LIMIT 1
)
SELECT pick FROM top_member
UNION ALL
SELECT pick FROM top_film;
```

Each `LIMIT 1` sits inside its own `WITH` part. In SQLite, an `ORDER BY` or `LIMIT` written straight before `UNION ALL` is an error. One written at the very end would sort and cut the stacked rows instead.

### In the interview

Say first that the two halves use different scores: all of them for the member, only February's for the film. Then say how each tie is broken.

Test it on small tables:

- two members with the same count
- two films with the same February average
- a member whose scores are mostly outside February
- a February score from another year
- a member and a film with the same name
- scores but none in February, and no scores at all

No column is ever `NULL`, so `COUNT(*)` and `AVG` need no extra care.

The query reads `scores` twice, once for each half. An index on `member_id` that the count can read in order saves grouping work, but the count still visits every score. In the film's half, `strftime` around the column stops a plain index on `scored_on` from finding February. For one known year, a date range such as `scored_on >= '2026-02-01' AND scored_on < '2026-03-01'` can use that index. For any year, store the month in its own column, or index the month expression.

A mid-level answer keeps the date rule in one half and breaks both ties. A senior answer also explains `UNION ALL` over `UNION`, and which filter an index can help.

### Check yourself

- Two members have the same count. What decides which one comes back?
- A film has a score from January. Which half of the answer does that score change?
- Why must the February filter stay out of the member count?
- When would `UNION` return one row where `UNION ALL` returns two?
- What does the film half return when no score is in February?
