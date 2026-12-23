A studio's staff call each other on an internal line. We want one row for each pair of people, with their number of calls and their total seconds.

Take four calls between Hal, Ina, Jo and Kit.

<figure data-figure="calls"></figure>

The question is hard because a pair has no direction, but the table stores one.

## Smaller name first, then group

### Step 1: group the names as they are

The first idea is to group by the two name columns. Hal and Kit called each other, and that is where it goes wrong.

<figure data-figure="as-dialled"></figure>

Jo and Hal have a smaller problem. Their row starts with Jo, but `person_a` must be Hal, the earlier name.

### Step 2: try keeping one direction

If direction is the trouble, we could keep only the calls that run the right way.

<figure data-figure="one-way"></figure>

The names now come out in order, but real calls are missing. We must keep every call.

### Step 3: write the two names in one order

So we change how each call is written, not which calls we keep. The earlier name always goes first, whoever dialled.

<figure data-figure="reorder"></figure>

In SQLite, `MIN` with two values gives the smaller of the two, within one row. `MAX` gives the larger. Text compares in text order, so the smaller name is the earlier one. Many other databases call these `LEAST` and `GREATEST`.

### Step 4: one row for each pair

Now a pair is two plain values, and `GROUP BY` can do its work.

<figure data-figure="bucket"></figure>

`COUNT(*)` counts the calls in each group, and `SUM(seconds)` adds their lengths. `ORDER BY person_a, person_b` puts the pairs in the order asked for.

### Step 5: add every call

Hal and Kit's two calls lasted equally long. It can be tempting to write `DISTINCT` to be safe from repeats.

<figure data-figure="lengths"></figure>

Each row is a call of its own, so there are no repeats to remove.

### The whole query

The first part puts each call's names in order. The second groups, counts and adds.

```sql
WITH pairs AS (
  SELECT MIN(dialled_by, reached) AS person_a,
         MAX(dialled_by, reached) AS person_b,
         seconds
  FROM intercom_calls
)
SELECT person_a, person_b, COUNT(*) AS call_count, SUM(seconds) AS total_seconds
FROM pairs
GROUP BY person_a, person_b
ORDER BY person_a, person_b;
```

### In the interview

Say first that a pair has no direction, so both orders of two names must become one key. Then say how you will build that key, before you write the grouping.

Test four small cases by hand:

- a pair where each person dialled the other
- a pair where only the later name dialled
- two calls of the same length in one pair
- an empty table, which returns no rows

Ask whether a name can be NULL. In SQLite, `MIN` and `MAX` of two values give NULL when either one is NULL, so such calls would lose the name they do have.

The query scans every call once, then groups them. An ordinary index on `(dialled_by, reached)` doesn't help the grouping, because the key is worked out from both columns. If this ran often, we could store the ordered names in the table, or index the two expressions, and add `seconds` to that index.

At mid level, get one key for both directions and keep every call. At senior level, also explain why a plain index doesn't match the key, and what you would store if the table grew very large.

### Check yourself

1. In step 1, why do Hal and Kit get two rows?
2. In step 2, which pair vanishes, and which pair loses only some of its calls?
3. In step 3, what do `MIN` and `MAX` give for the call Jo made to Hal?
4. In step 4, which rows fold into one, and what makes them match?
5. In step 5, which call does `SUM(DISTINCT seconds)` leave out?

## Stack both directions, then group

We can also put the names in order without `MIN` and `MAX`. Split the calls into two halves by which name comes first, swap the columns in one half, and stack the halves. Stack them with `UNION ALL`, because `UNION` would lose one of Hal and Kit's equal calls.

<figure data-figure="stack"></figure>

```sql
WITH one_way AS (
  SELECT dialled_by AS person_a, reached AS person_b, seconds
  FROM intercom_calls
  WHERE dialled_by < reached
  UNION ALL
  SELECT reached AS person_a, dialled_by AS person_b, seconds
  FROM intercom_calls
  WHERE reached < dialled_by
)
SELECT person_a, person_b, COUNT(*) AS call_count, SUM(seconds) AS total_seconds
FROM one_way
GROUP BY person_a, person_b
ORDER BY person_a, person_b;
```

It gives the same rows, but it reads the table twice and takes more text. Use it where the database has no function for the smaller of two values. A `CASE` for each name would also do, with one read.
