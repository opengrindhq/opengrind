A survey team has pushed four stakes into a field. We want the shortest straight-line distance between any two of them.

<figure data-figure="field"></figure>

Measuring one line is school geometry. The hard part is deciding which pairs to measure. If we miss the closest pair, or let a stake pair with itself, the answer is wrong.

## Pair each stake with the later ones

### Measure one line

The table holds positions, not distances. So we start with two stakes and work out the line between them.

<figure data-figure="one-line"></figure>

This is Pythagoras' theorem, and the result is called the Euclidean distance. In SQL the two gaps are `a.east_m - b.east_m` and `a.north_m - b.north_m`, where `a` and `b` are the two stakes.

### Put two stakes on one row

A query works on one row at a time, and our two stakes sit on two rows. A self-join fixes that: the query reads the same table twice, under the names `a` and `b`. The next picture shows every joined row as one cell, with `a` down the side and `b` along the top.

<figure data-figure="every-match"></figure>

The condition `a.stake_id < b.stake_id` does two jobs. It stops a stake meeting itself, and it keeps each pair once. Of any two different ids exactly one is lower, so no pair is missed.

### Measure every pair that is left

The database now does the same sum on each row.

<figure data-figure="six-pairs"></figure>

### Keep the smallest, then round

`MIN` reads all the rows and gives back one number. It can be used on the sums or on the distances, and only one of those is a length.

<figure data-figure="smallest"></figure>

Rounding goes last because only one number needs it.

### Let stakes share a line

The id test looks odd at first, since the question never mentions ids. It is tempting to compare positions instead. The next two fields show what that loses.

<figure data-figure="shared-line"></figure>

Two different stakes may share an east value or a north value. They never share an id.

### Check a field with no pair

With fewer than two stakes there is nothing to measure. The question still wants one row, holding `NULL`.

<figure data-figure="lone-stake"></figure>

An empty table gives the same row, for the same reason.

Here is the whole query.

```sql
SELECT ROUND(MIN(SQRT(
         (a.east_m - b.east_m) * (a.east_m - b.east_m)
       + (a.north_m - b.north_m) * (a.north_m - b.north_m)
       )), 2) AS shortest_distance
FROM field_stakes AS a
JOIN field_stakes AS b
  ON a.stake_id < b.stake_id;
```

### In the interview

Say what a pair is before you write anything: two different stakes, each pair once. Then give the distance for one pair, and say that `MIN` and `ROUND` come last.

Test it on small tables. Try two stakes with the same east value, two with the same north value, one stake, and no stakes. Try a negative coordinate too: subtracting still gives the right gap.

No two stakes stand on the same spot here. If two did, the id test would still pair them and return zero, which would be right. No coordinate is `NULL` either. If one could be, every distance from that stake would be `NULL`, and `MIN` would skip it.

The join makes n × (n − 1) / 2 rows for n stakes, so ten times the stakes means about a hundred times the work. The primary key on `stake_id` helps find the later stakes, but every pair is still measured. `MIN` needs no sort. A bigger sum always has a bigger root, so `SQRT(MIN(...))` gives the same answer and takes one root instead of one a row.

A mid-level answer gets the pairs right and explains the id test. A senior answer also says how the pairs grow, and how to skip far ones. Measure a few pairs first, and call the best distance d. Any closer pair has an east gap below d, so an index on `east_m` lets each stake look only at stakes that near.

### Check yourself

- Why does the sum of the two squares not answer the question on its own?
- What does `MIN` return if a stake may meet itself?
- Which cells of the big table does `a.stake_id < b.stake_id` drop, and why is each safe to drop?
- Which pair is lost if we ask for different east values?
- Why does a field with one stake give a row and not an empty result?

## Compare every other stake, both orders

We can ask only that the two ids differ. Each pair then appears twice, once each way round.

<figure data-figure="both-ways"></figure>

```sql
SELECT ROUND(MIN(SQRT(
         (a.east_m - b.east_m) * (a.east_m - b.east_m)
       + (a.north_m - b.north_m) * (a.north_m - b.north_m)
       )), 2) AS shortest_distance
FROM field_stakes AS a
JOIN field_stakes AS b
  ON a.stake_id <> b.stake_id;
```

For this question it only costs more. It is the better start when each stake needs its own answer, such as the distance to its nearest neighbour. Then every stake must meet all the others, and `GROUP BY a.stake_id` gives one row for each stake.
