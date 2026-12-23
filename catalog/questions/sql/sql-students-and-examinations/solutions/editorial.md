A music school tests its pupils on instruments. It wants a full table: every pupil, every instrument, and how many times that pupil was tested on it. The school calls each test a sitting.

The small school below is the example we follow.

<figure data-figure="school"></figure>

The hard part is the pairs with no sitting. The answer must list them, and the table of sittings knows nothing about them.

## Every pair first, then count its sittings

### Counting the sittings loses pairs

The obvious start is the table of sittings. Join each sitting to its pupil and its instrument, group by the two, and count. It gives no error, and what it lists is correct.

Look at how much of the answer it lists.

<figure data-figure="lost-pairs"></figure>

A group exists only if some row falls into it. Cleo has no sitting, so there is no group for Cleo. The list of pairs has to come from somewhere else.

### Make the list of pairs

The pupils table holds every pupil. The instruments table holds every instrument. A `CROSS JOIN` puts every row of one table beside every row of the other, with no condition to match.

<figure data-figure="every-pair"></figure>

These are the rows of the answer, made before we look at a single sitting. What's left is to put a count beside each one.

### Attach the sittings to their pairs

Next we join the sittings to the pairs. A plain `JOIN` would drop every pair with no sitting, and we would be back where we started. A `LEFT JOIN` keeps every row on its left side, which here is the list of pairs.

A sitting belongs to a pair when the pupil and the instrument both match, so the `ON` clause has two conditions.

<figure data-figure="attach"></figure>

It is easy to write only the first condition. The query still runs, and the harp fills up with flute sittings.

<figure data-figure="half-match"></figure>

### Count the sittings, not the rows

Now group the joined rows by pair and count. What goes inside `COUNT` matters, because a pair with no sitting still has a row.

<figure data-figure="what-to-count"></figure>

`sitting_id` is never NULL in its own table. So a NULL here always means that the join found no sitting.

`COUNT(DISTINCT sat_on)` also skips NULL, and it gives 0 for the empty pairs. It goes wrong somewhere else: on Ana's flute sittings.

<figure data-figure="one-day"></figure>

### Group by the id, not the name

Nothing stops two pupils from having the same name. We leave our example for a moment and look at a school where that happens.

<figure data-figure="same-name"></figure>

The name is only for show. The id says who the pupil is, so `pupil_id` goes in `GROUP BY`, beside `instrument_code`.

### The whole query

```sql
SELECT p.pupil_name, i.instrument_label, COUNT(g.sitting_id) AS sittings
FROM pupils p
CROSS JOIN instruments i
LEFT JOIN grade_sittings g
  ON g.pupil_id = p.pupil_id AND g.instrument_code = i.instrument_code
GROUP BY p.pupil_id, i.instrument_code;
```

Some databases insist that every selected column is also in `GROUP BY`. There, add `p.pupil_name` and `i.instrument_label` after the ids. The groups stay the same.

### In the interview

Say first how many rows the answer has: the number of pupils times the number of instruments. That tells you the pairs come from those two tables. It also gives you a check on your result.

Test it on small tables:

- a pupil who never sat a test;
- an instrument nobody was tested on;
- two sittings on the same day;
- two pupils with the same name;
- no pupils at all, which must return no rows.

The answer has one row per pair, so the work can never be less than the number of pairs. An index on `grade_sittings(pupil_id, instrument_code)` lets each pair go straight to its own sittings. Without it, the database may read the whole table of sittings for each pair, or build an index of its own first.

A mid-level answer makes the pairs first and explains why `COUNT(*)` is wrong here. A senior answer also gives the row count and the index. It may offer to count the sittings per pair first and then attach those totals to the pairs. The join then carries at most one row per pair, but a missing total is NULL and must be turned into 0.

### Check yourself

- Why can't the table of sittings supply the list of pairs?
- How many rows does the answer have with 4 pupils and 5 instruments?
- What does Ana's harp row show if the join matches on `pupil_id` alone?
- What does `COUNT(*)` give Cleo on the harp, and why?
- When would counting different dates give a number that is too small?
- What happens to two pupils called Kim if you group by the name?

## For each pair, count its sittings in a subquery

The list of pairs stays the same. In place of a join and a group, each pair runs its own small count over the sittings.

<figure data-figure="look-up"></figure>

```sql
SELECT p.pupil_name,
       i.instrument_label,
       (SELECT COUNT(*)
        FROM grade_sittings g
        WHERE g.pupil_id = p.pupil_id
          AND g.instrument_code = i.instrument_code) AS sittings
FROM pupils p
CROSS JOIN instruments i;
```

There is no `GROUP BY`, so names can't merge, and `COUNT(*)` can't count an empty row. That makes it hard to get wrong. Use `COUNT`, though: `SUM(1)` over no rows gives NULL, not 0.

It runs one search for each pair. With the index above, that is about the same work as the join. Without the index, each search may read every sitting, while the join leaves the database free to pick a better plan. Prefer the join on big tables, or when you need several totals for each pair.
