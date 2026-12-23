A warehouse stocks two categories of items, prime and non-prime, on one floor. Stock goes in by the batch: one item of every type in the category. Prime batches go first, and non-prime batches get the floor that is left. We want the number of items stocked in each category.

Take a small floor, four prime types and two non-prime types.

<figure data-figure="floor-and-types"></figure>

The question is hard because the second count depends on the first. We can't know how many non-prime batches fit until the prime batches are in place.

## Pack prime batches, then non-prime batches into the rest

### Step 1: measure one batch

Stock moves in batches, so a single item's area doesn't help yet. We need two numbers for each category: the area one batch takes, and how many items it holds.

`GROUP BY category` puts the types of a category together. `SUM(unit_area)` is the area of one batch, and `COUNT(*)` is the number of types, which is also the number of items in a batch.

<figure data-figure="one-batch"></figure>

We name this result `sizes`, in a `WITH`, a named step the rest of the query can read.

### Step 2: place the prime batches

Prime goes first, so it has the whole floor to itself. We could add one batch at a time until the next one doesn't fit. The picture does that, then gets the same count with one division.

<figure data-figure="prime-first"></figure>

In SQLite, a whole number divided by a whole number keeps the whole part and drops the rest. That is the rule we want here, because a batch that doesn't fit completely is not stocked.

If one side of the division is a decimal, the fraction stays. Here is what that does on the same floor.

<figure data-figure="part-batch"></figure>

The part batch does harm twice. It adds prime items that aren't there, and it uses up the floor the non-prime batch needed. Some databases divide whole numbers as decimals, and there you round down with `FLOOR`.

### Step 3: give non-prime what is left

Now the non-prime batches. It's tempting to repeat the same division with the other batch area. Step through that first, then the right count.

<figure data-figure="whose-floor"></figure>

So the area left is the whole floor, minus the prime batches times the area of one. We divide that by the area of a non-prime batch. This is why `prime_batches` is a step of its own: the non-prime step reads its result.

### Step 4: turn batches into items

Both counts are batches so far, and the question asks for items.

<figure data-figure="items"></figure>

The number of types is already in `sizes`, so this step is one multiplication for each category.

### Step 5: always return both rows

Each category needs a row, even when nothing fits. That can happen to prime, when one batch is bigger than the floor. It can happen to non-prime, when prime leaves too little.

<figure data-figure="empty-category"></figure>

We write the two rows out and stack them with `UNION ALL`, so neither depends on a batch fitting. `UNION ALL` promises no order. A small `sort_key`, 0 for prime and 1 for non-prime, lets `ORDER BY` put prime first. Sorting by the name would put non-prime first.

### The whole query

Each step has its own name, and each reads the ones before it.

```sql
WITH sizes AS (
  SELECT category, SUM(unit_area) AS batch_area, COUNT(*) AS kinds
  FROM item_types
  GROUP BY category
),
prime_type AS (
  SELECT batch_area, kinds FROM sizes WHERE category = 'prime'
),
non_prime_type AS (
  SELECT batch_area, kinds FROM sizes WHERE category = 'non-prime'
),
prime_batches AS (
  SELECT (SELECT total_area FROM warehouse) / batch_area AS batches
  FROM prime_type
),
non_prime_batches AS (
  SELECT ((SELECT total_area FROM warehouse)
          - (SELECT batches FROM prime_batches) * (SELECT batch_area FROM prime_type)
         ) / batch_area AS batches
  FROM non_prime_type
),
stocked AS (
  SELECT 0 AS sort_key, 'prime' AS category,
         (SELECT batches FROM prime_batches) * (SELECT kinds FROM prime_type) AS items_stocked
  UNION ALL
  SELECT 1, 'non-prime',
         (SELECT batches FROM non_prime_batches) * (SELECT kinds FROM non_prime_type)
)
SELECT category, items_stocked
FROM stocked
ORDER BY sort_key;
```

A `SELECT` in brackets, such as `(SELECT total_area FROM warehouse)`, stands for one value. That works because `warehouse` has one row, and so does each step between `sizes` and `stocked`.

### In the interview

Say first what one batch is, and that prime is placed before non-prime. Then say that you will count batches, and turn them into items at the end.

Test four small floors by hand: one too small for a prime batch, one that prime fills exactly, one that leaves room for exactly one non-prime batch, and an empty floor. No column here is NULL. If a category could have no types at all, `sizes` would have no row for it, and its count would come out NULL. You would then turn that into 0 with `COALESCE`.

The query reads `item_types` once to total each category, and the rest is arithmetic on single values. So the work grows with the number of types, not with the size of the floor. An index on `category` changes little, because every row is read anyway.

At mid level, get the leftover floor and the whole batches right. At senior level, also say how the division behaves in other databases, and how you would handle many warehouses, with one row for each warehouse and category.

### Check yourself

1. In step 1, why do we need both the sum of the areas and the count of the types?
2. In step 2, why does the division have to drop its fraction, and which count goes wrong first if it doesn't?
3. In step 3, what two things would stand on the same floor if you divided the whole area again?
4. In step 4, when are batches and items the same number?
5. In step 5, why does the query need a `sort_key` at all?
