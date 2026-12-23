A school stores friendships between pupils, one row for each. We want every pair of friends who share at least three other friends.

This small table is the example we follow. Beside it, each pupil's friends are read off by hand.

<figure data-figure="ties"></figure>

Finding shared friends is easy once we have those lists. The hard part is building them. A friendship may be stored in either order, or in both.

## Both orders in one list, then count shared friends per pair

### Step 1: find every friend

A pupil's id can sit in `pupil_a` or in `pupil_b`. A query that looks in one column misses some friends. We follow pupil 1.

<figure data-figure="friend-list"></figure>

So we read the table twice, once as stored and once with the two columns swapped. `UNION` stacks the two results and removes repeated rows.

```sql
SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
UNION
SELECT pupil_b, pupil_a FROM classmate_ties
```

We call this list `friend`. A row says that `b` is a friend of `a`. A `WITH` clause gives it that name, so the rest of the query can use it like a table.

### Step 2: one row for each pair

The friend list now holds every friendship in both orders. That is right for looking up friends, and wrong for listing pairs.

<figure data-figure="pairs"></figure>

The test `a < b` does two jobs. It keeps each pair once, and it puts the smaller id in `pupil_low`. We call this list `pair`. Every row in it comes from a friendship, so the two pupils are always friends.

### Step 3: find who a pair shares

A shared friend is on both pupils' lists. So we join `friend` twice, once for each pupil of the pair. We call the two copies `f1` and `f2`. `f1` holds the friends of `pupil_low`, and `f2` the friends of `pupil_high`.

<figure data-figure="shared"></figure>

The condition `f2.b = f1.b` keeps a friend only when both lists have it. The two pupils never count themselves, because no pupil is on their own list.

### Step 4: count for every pair

The joins run for all the pairs together. `GROUP BY` then makes one group for each pair, and `HAVING` tests the group's count.

<figure data-figure="count"></figure>

Pupils 1 and 2 sit exactly on the bar. Writing `> 3` would lose them, and `>= 2` would let in pairs who share only two.

A pair who share nobody has no row after the joins, so it has no group. That is fine here, since such a pair could never reach three.

### Two wrong places to get the pairs

It is tempting to skip the pair list and use the stored rows as pairs. The friend list is still right, so every count is right. The rows are not.

<figure data-figure="twice"></figure>

The other shortcut is to compare any two pupils and keep those who share three friends. It passes on our example. This table shows what it forgets.

<figure data-figure="strangers"></figure>

Starting from `pair` avoids both mistakes: each friendship is there once, and nobody else is.

### The whole query

```sql
WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
),
pair AS (
  SELECT a AS pupil_low, b AS pupil_high FROM friend WHERE a < b
)
SELECT p.pupil_low AS pupil_low,
       p.pupil_high AS pupil_high,
       COUNT(DISTINCT f1.b) AS shared_friends
FROM pair p
JOIN friend f1 ON f1.a = p.pupil_low
JOIN friend f2 ON f2.a = p.pupil_high AND f2.b = f1.b
GROUP BY p.pupil_low, p.pupil_high
HAVING COUNT(DISTINCT f1.b) >= 3
ORDER BY p.pupil_low, p.pupil_high;
```

`UNION` has already removed the repeats, so a plain `COUNT(*)` gives the same numbers here. `DISTINCT` says what we mean, and it keeps the count right if someone later writes `UNION ALL`, which keeps repeats.

### In the interview

Ask first how a friendship is stored: once or twice, and in which order. Then say your plan: a list with both orders, one row for each pair, then the shared friends.

Test it on small tables:

- a friendship stored in both orders, and one stored twice in the same order;
- a pair who share exactly three friends, and a pair who share two;
- two pupils who share three friends but are not friends;
- an empty table, which must return nothing.

`UNION` reads the table twice and sorts or hashes the rows to find repeats. The joins cost more. For each pair, the database looks through one pupil's friends and checks each against the other's list. A few pupils with very many friends can take most of the time.

If this query runs often, store the friend list as its own table with an index on `(a, b)`. Then each check is a quick lookup.

A mid-level answer builds the list in both orders and returns each pair once. A senior answer also says why the pairs must come from friendships, and which pupils make the joins slow.

### Check yourself

- In step 1, why does reading `pupil_a` alone miss pupil 5?
- In step 2, what two things does `a < b` do?
- In step 3, why does pupil 2 not count as a friend that 1 and 2 share?
- In step 4, what would `> 3` return on our example?
- Why can a pair who are not friends never appear in the result?

## Compare the two friend lists with INTERSECT

`INTERSECT` returns the rows that two queries have in common. So we can ask one question for each pair: which ids are on both friend lists? A subquery counts them.

```sql
WITH friend AS (
  SELECT pupil_a AS a, pupil_b AS b FROM classmate_ties
  UNION
  SELECT pupil_b, pupil_a FROM classmate_ties
),
pair AS (
  SELECT a AS pupil_low, b AS pupil_high FROM friend WHERE a < b
),
scored AS (
  SELECT p.pupil_low AS pupil_low,
         p.pupil_high AS pupil_high,
         (SELECT COUNT(*) FROM (
            SELECT b FROM friend WHERE a = p.pupil_low
            INTERSECT
            SELECT b FROM friend WHERE a = p.pupil_high
          )) AS shared_friends
  FROM pair p
)
SELECT pupil_low, pupil_high, shared_friends
FROM scored
WHERE shared_friends >= 3
ORDER BY pupil_low, pupil_high;
```

The first two steps are the same. `INTERSECT` removes repeats itself, so no `DISTINCT` is needed. The count is an ordinary column by the time we test it, so `WHERE` does the work of `HAVING`.

It reads much like the question, and it keeps a pair who share nobody, with a count of 0, until the last test. That helps when the result must list every pair. The subquery runs again for each pair, though, and some databases don't let a query nested this deep use the pair's ids. Prefer the joins on a large table.
