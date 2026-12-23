A toy shop sells kits of three sticks. For each kit, we say Yes if the three sticks can close into a triangle, and No if they can't.

Take five kits. Each side must be above 0 and shorter than the other two added together.

<figure data-figure="meet"></figure>

Two things make this hard. The side that is too long can sit in any column. And a side can be exactly level with the other two together, which must count as No.

## Check each side against the other two

### Step 1: see what the rule means

Before any SQL, build the kits by hand. Lay the longest stick on the table, and join one short stick to each of its ends.

<figure data-figure="lay-flat"></figure>

The two short sticks must reach past each other, so together they must be longer than the longest one. Level is not enough. A kit with a zero side has only two sticks, so it fails too.

### Step 2: try one test

A first query might test one column: `side_a < side_b + side_c`. Watch kits 2 and 3.

<figure data-figure="one-test"></figure>

The test is right only when the longest side happens to be in `side_a`. We don't know which column holds the longest side, so one column is not enough.

### Step 3: test every side

So we write the same test for each side. Whichever column holds the longest side, one of the three tests looks at it.

<figure data-figure="three-tests"></figure>

The tests on the shorter sides do no harm. In a kit with no zero side, a shorter side is always less than the longest side plus the other one.

Every test must be true, so we join them with `AND`. It is easy to write `OR` instead, as in "some two sides add up to more than the third". Compare the two.

<figure data-figure="and-or"></figure>

### Step 4: keep the comparison strict

The statement says a side level with the other two together is not shorter. So `<` is right and `<=` is wrong. Kits 3 and 4 show the difference.

<figure data-figure="level"></figure>

The rule also says every side must be above 0. The three strict tests cover that already, as these kits with a zero side show.

<figure data-figure="zero-side"></figure>

So `side_a > 0` and its two partners change no answer here. We still write them, because the statement names that rule, and a reader sees it at once.

### The whole query

A `CASE` expression picks a value for each row: the `THEN` value when its test is true, and the `ELSE` value otherwise.

```sql
SELECT kit_id,
       CASE WHEN side_a > 0 AND side_b > 0 AND side_c > 0
             AND side_a < side_b + side_c
             AND side_b < side_a + side_c
             AND side_c < side_a + side_b
            THEN 'Yes' ELSE 'No' END AS can_form_triangle
FROM stick_kits
ORDER BY kit_id;
```

The tests belong in the `CASE`, not in a `WHERE`. A `WHERE` would drop the kits that need a No. Follow each arrow from a stored kit to its row in the answer.

<figure data-figure="answer"></figure>

### In the interview

Say the rule first: every side is shorter than the other two together. Then ask about the two edges, a side of 0 and a side exactly level with the other two.

Test these kits by hand:

- sides 2, 9 and 3, and the same lengths with the 9 in each of the other columns;
- sides 2, 4 and 6, which are level;
- sides 5, 0 and 5, with a zero side;
- sides 4, 4 and 4, which are equal and must be Yes;
- an empty table, which returns no rows.

No side is NULL here. If one were, a comparison with it would give NULL, which is not true. The `AND` could then never be true, so the kit would get No.

The query reads each kit once and returns every kit, so the work grows with the number of rows. An index on a side can't skip any rows. `kit_id` is the primary key, so the database can usually read the rows in that order and skip the sort.

A mid-level answer has three strict tests joined with `AND`. A senior answer also explains why one test on the longest side is enough, and why the zero check changes nothing under `<` but matters under `<=`.

### Check yourself

1. In step 1, why do sticks of 2, 4 and 6 not make a triangle?
2. In step 2, why does the test on `side_a` say Yes to kit 2?
3. In step 3, which test catches kit 3, and why does `OR` let it through?
4. In step 4, which kit does the zero check stop under `<=`, and which kit still gets a wrong Yes?
5. In step 4, why can a kit with a zero side never pass all three tests with `<`?

## Compare the longest side with the total

Step 1 needed only one comparison, because we could see which stick was longest. SQLite can find it too: `MAX` with several values gives the largest of them in the same row.

<figure data-figure="longest-only"></figure>

`MIN` with several values gives the smallest, so one test covers the zero rule. As before, `<` already refuses a zero side, and this test only states the rule.

```sql
SELECT kit_id,
       CASE WHEN MIN(side_a, side_b, side_c) > 0
             AND 2 * MAX(side_a, side_b, side_c) < side_a + side_b + side_c
            THEN 'Yes' ELSE 'No' END AS can_form_triangle
FROM stick_kits
ORDER BY kit_id;
```

It reads the table once too, so it costs about the same. It is shorter, but the reader has to work out why twice the longest is compared with the total. `MAX` over several columns is also not standard: many databases call it `GREATEST`, and call the smallest `LEAST`. Prefer the three tests for three sides. The idea of the longest side pays off with more sides, where one test on the longest replaces a test for each side.
