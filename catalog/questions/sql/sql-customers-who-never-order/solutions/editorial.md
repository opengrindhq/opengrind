A bike-share scheme wants the riders who have never taken out a bike.

We follow four riders, Ada, Bo, Cy and Di, and four rentals.

<figure data-figure="meet"></figure>

The riders we want have no row in `rentals`. So we must test that something is missing, and one rental with no rider can upset that test.

## Keep riders with no matching rental

### Step 1: why a list of ids fails

The query most people write first reads like the question. Keep a rider whose id is not in the list of ids from `rentals`:

```sql
SELECT rider_name
FROM riders
WHERE rider_id NOT IN (SELECT rider_id FROM rentals);
```

On our rows it returns nothing, though Ada, Cy and Di should come back.

<figure data-figure="list-check"></figure>

Bo gets false rather than NULL because one id in the list equals Bo's. One false settles the test, whatever the unknown id is.

This bug is easy to miss. The query is right until the first rental with no rider arrives, and then it returns no rows and no error.

### Step 2: look for one matching rental

`NOT IN` needs every id in the list to be different. We turn the question round: is there one rental with this rider's id?

In SQL this is a subquery that uses a column of the outer row, called a correlated subquery:

```sql
SELECT 1
FROM rentals t
WHERE t.rider_id = r.rider_id
```

Here `r` is the rider being checked. The picture runs the search for Bo, then for Ada.

<figure data-figure="one-rider"></figure>

Only the existence of a row matters, so the subquery selects a plain `1`. The search can stop at the first match.

### Step 3: keep the riders with nothing found

`EXISTS` is true when its subquery finds at least one row. `NOT EXISTS` is the opposite, and it is what "never" means here.

<figure data-figure="decide"></figure>

A rider with five rentals is left out just like a rider with one. The search asks whether a rental is there, not how many.

### Step 4: one row for each rider

Some people add `DISTINCT` to be safe. No rider can repeat here, because each row of `riders` is checked once. Two different riders can share a name, though.

<figure data-figure="same-name"></figure>

### The whole query

```sql
SELECT r.rider_name
FROM riders r
WHERE NOT EXISTS (
  SELECT 1
  FROM rentals t
  WHERE t.rider_id = r.rider_id
);
```

Keeping the rows that have no match in another table is called an anti-join.

### In the interview

Ask first whether `rider_id` can be NULL in `rentals`. Then say that you will check each rider for a matching rental, and why you avoid `NOT IN`.

If you do write `NOT IN`, add `WHERE rider_id IS NOT NULL` inside the subquery. That makes it correct, but someone has to remember it.

Test the query on small tables:

- a rental with a NULL `rider_id`;
- a rider with several rentals;
- two riders with the same name and no rentals;
- no rentals at all, which must return every rider;
- a table where every rider has rented, which must return nothing.

The query reads each rider once and looks for one rental. An index on `rentals(rider_id)` takes the database straight to it. Without an index, the database may scan the rentals again for each rider, though many build a temporary lookup table first.

A mid-level answer returns Ada, Cy and Di, and says that a rental with no rider matches nobody. A senior answer also explains why `NOT IN` returns nothing here, and which index the check needs.

### Check yourself

1. In step 1, why does Ada get NULL from `NOT IN`, when Bo gets false?
2. In step 2, why does the rental with no rider not count as a match for Ada?
3. In step 3, why can `NOT EXISTS` never be NULL?
4. In step 4, how many rows should two riders called Noa give, and what does `DISTINCT` do to them?

## Join every rider and keep the empty side

A join can make the same check. A `LEFT JOIN` attaches to each rider the rentals with the same `rider_id`, and keeps a rider who has none. Then `WHERE` keeps the rows whose `rental_id` is NULL. That column is the primary key of `rentals`, so a real rental always has one.

<figure data-figure="empty-side"></figure>

```sql
SELECT r.rider_name
FROM riders r
LEFT JOIN rentals t ON t.rider_id = r.rider_id
WHERE t.rental_id IS NULL;
```

Write `IS NULL`, not `= NULL`. A comparison with NULL is never true, so `= NULL` returns nothing.

Counting is a tempting last step instead: group the joined rows by rider and keep a count of zero.

<figure data-figure="count-rows"></figure>

So `HAVING COUNT(*) = 0` keeps nobody, while `HAVING COUNT(t.rental_id) = 0` works. The `IS NULL` test is simpler, since it needs no groups.

The join returns the same rows as `NOT EXISTS`, and many databases run both the same way. Some databases build all of Bo's joined rows before removing them, while `NOT EXISTS` can stop at the first. Prefer `NOT EXISTS`, which also reads like the question. The join is better when the result must list every rider with their rentals too: drop the `WHERE` and keep the join.
