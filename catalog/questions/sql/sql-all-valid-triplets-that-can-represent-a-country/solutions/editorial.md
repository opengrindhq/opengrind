A council picks one delegate from each of three lists, and the three names must all be different. Here are three short lists, and the valid choices worked out by hand.

<figure data-figure="lists"></figure>

The hard part is small and easy to miss. Three names make three pairs, and a query that checks only two of them looks right on many lists.

## Every combination, then keep the valid ones

### Build every choice

The tables have no column that links them. Any north entry can go with any south entry and any reserve entry. So we first build every choice, valid or not, with `CROSS JOIN`, a join that pairs every row with every row.

<figure data-figure="every-choice"></figure>

The number of choices is the three list sizes multiplied. If one list is empty, the product is zero, so no row comes back. We need no special case for it.

### Test each pair

Now we drop the choices that repeat a name. `<>` means "is not equal to", and it compares two names at a time. Three names need three tests.

<figure data-figure="tests"></figure>

### The pair that gets forgotten

It is tempting to test each list against the next one and stop. North differs from south, and south differs from reserve, so it feels finished.

<figure data-figure="two-tests"></figure>

"Is equal to" carries over: if a equals b and b equals c, then a equals c. "Is not equal to" doesn't. So the first and the last name need a test of their own.

### entry_id is not a link

All three tables have an `entry_id`, and joining on it is a habit. Here it is wrong.

<figure data-figure="by-entry"></figure>

### Compare the names as they are

Another habit is to tidy text before comparing it. The statement says that names count exactly as stored.

<figure data-figure="exact"></figure>

SQLite compares text exactly by default, so a plain `<>` is all we need. Some other databases ignore case unless told not to.

### Keep the repeats

Two rows of the answer can be the same. It looks like a mistake, and it is tempting to add `DISTINCT`.

<figure data-figure="twice"></figure>

Here is the whole query. `AS` gives each output column its name.

```sql
SELECT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
CROSS JOIN south_delegates s
CROSS JOIN reserve_delegates r
WHERE n.delegate_name <> s.delegate_name
  AND n.delegate_name <> r.delegate_name
  AND s.delegate_name <> r.delegate_name
ORDER BY north_name, south_name, reserve_name;
```

### In the interview

Say two things first: every row must meet every row, and three names make three pairs. Then say how many choices exist before any filter, which is the three list sizes multiplied.

Test it on small tables:

- a name shared by north and reserve only
- the same name in all three lists
- a name entered twice in one list
- names that differ only by case, or by a space at the end
- one empty list

No name can be `NULL` here. If one could, `<>` with a `NULL` gives `NULL`, not true, and `WHERE` would drop the row. So ask what a missing name should mean.

The cost is the number of choices. Lists of a thousand names each make a billion of them, and most are valid, so most must be returned and sorted. An index on `delegate_name` helps little: it finds equal names fast, and here we want nearly all the others.

A mid-level answer has all three tests and no join on `entry_id`. A senior answer also predicts the row count, keeps the repeated rows and says why, and asks whether anyone needs every choice or only how many there are.

### Check yourself

- How many choices do lists of three, two and two names make before any test?
- Which test drops a choice of Ada, Cy, Ada?
- Why don't the other two tests catch it?
- What would joining on `entry_id` leave out?
- Why must Ada and ada stay two different names?
- When are two equal rows both right?

## Pairwise tests inside the join conditions

A test can also go in the `ON` of the join that brings its second name. North against south goes in the first join. The two tests that need the reserve name go in the second.

<figure data-figure="early"></figure>

```sql
SELECT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
JOIN south_delegates s
  ON n.delegate_name <> s.delegate_name
JOIN reserve_delegates r
  ON n.delegate_name <> r.delegate_name
 AND s.delegate_name <> r.delegate_name
ORDER BY north_name, south_name, reserve_name;
```

For inner joins, a test gives the same rows in `ON` or in `WHERE`. It is rarely faster, because most databases run a `WHERE` test as early as they can anyway. Choose this form when you want each join to show its own rule. The first form puts all three tests in one place, so a missing one is easier to spot.
