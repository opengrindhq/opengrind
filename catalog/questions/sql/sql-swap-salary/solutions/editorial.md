A crew works early and late shifts, and today everyone trades. Early becomes late, and late becomes early. The table keeps one row for each member, and we return a swapped copy of it.

Take four members. Fay holds early and Ira holds late. Gil's row says Off, and Hal has no shift yet, so Hal's is NULL.

<figure data-figure="meet"></figure>

The swap goes both ways at once, and that is what makes it hard. Change one word first, and the new values look just like the old ones.

## One pass with a branch per label

### Step 1: see why two steps fail

A swap sounds like two jobs, so let's try it as two steps. Watch Fay.

<figure data-figure="two-steps"></figure>

After step one, the table has forgotten that Fay started on early. Doing the steps in the other order only moves the problem to Ira. So each row needs one decision, made from the shift that was stored.

### Step 2: decide each row once

A `CASE` expression picks a value for one row. It runs its `WHEN` tests from the top, takes the value of the first true one, and stops. We write one test for each word.

<figure data-figure="two-tests"></figure>

The new shift goes into the result, never back into the row being tested. That is why Fay is safe now. But two members have no value yet.

### Step 3: keep every other value

Gil and Hal passed neither test. The task wants their shifts exactly as stored, so compare the `CASE` without an `ELSE` and with one.

<figure data-figure="keep-rest"></figure>

`ELSE shift_slot` covers everything we didn't name: Off, NULL, or a word nobody has typed yet. No separate test for NULL is needed.

### Step 4: write both words in the query

You may be tempted to find the other word in the table. `MIN` and `MAX` give the first and last word in the alphabet, so a lookup could give each row the one it doesn't hold. That works only while early and late are the only words stored, and both are there. Try a rota where everyone holds early.

<figure data-figure="one-word"></figure>

A row's new shift must depend on that row alone. So both words belong in the query.

### The whole query

```sql
SELECT crew_id,
       member_name,
       CASE WHEN shift_slot = 'early' THEN 'late'
            WHEN shift_slot = 'late' THEN 'early'
            ELSE shift_slot END AS shift_slot
FROM crew_rota
ORDER BY crew_id;
```

`AS shift_slot` gives the new column the name the task asks for. Follow each arrow from a stored row to the row that comes back.

<figure data-figure="answer"></figure>

### In the interview

Say first that each row's new shift depends only on its own old shift. Then ask what should happen to a value that is neither word, before you write the `CASE`.

Test four small tables by hand:

- a table with an Off and a NULL, which must both stay;
- a table where everyone holds the same shift;
- a table with one row;
- an empty table, which must return no rows.

The query reads each row once and returns every row, so no index can skip any rows. `crew_id` is the primary key, so the database can usually read the rows in that order and skip the sort.

The interviewer may ask you to change the stored table instead. The same `CASE` works there, in one statement:

```sql
UPDATE crew_rota
SET shift_slot = CASE WHEN shift_slot = 'early' THEN 'late'
                      WHEN shift_slot = 'late' THEN 'early'
                      ELSE shift_slot END
WHERE shift_slot IN ('early', 'late');
```

SQL works out each new value from the row as it was before the statement, so nothing flips twice. The `WHERE` leaves Off and NULL alone, and saves writing rows that don't change.

A mid-level answer gets the single `CASE` and its `ELSE`. A senior answer also explains why one statement is safe where two are not. It also says what running the change twice does: the second run swaps everyone back.

### Check yourself

1. In step 1, which two members look the same after step one, and why does that break step two?
2. In step 2, why is Fay's new late never tested?
3. In step 3, what does Gil get without the `ELSE`, and why does Hal look right by luck?
4. In step 4, what do `MIN` and `MAX` give when everyone holds early?

## Three filtered copies stacked together

We can also read the table three times. Each copy keeps only some of the rows and gives them their new shift. `UNION ALL` stacks the copies into one result.

<figure data-figure="copies"></figure>

The third filter is the one to be careful with. `NOT IN ('early', 'late')` looks like "everything else", but it misses a member with no shift.

<figure data-figure="third-filter"></figure>

So the third copy asks for NULL by name.

```sql
SELECT crew_id, member_name, 'late' AS shift_slot
FROM crew_rota
WHERE shift_slot = 'early'
UNION ALL
SELECT crew_id, member_name, 'early' AS shift_slot
FROM crew_rota
WHERE shift_slot = 'late'
UNION ALL
SELECT crew_id, member_name, shift_slot
FROM crew_rota
WHERE shift_slot IS NULL OR shift_slot NOT IN ('early', 'late')
ORDER BY crew_id;
```

It gives the same rows, but it reads the table three times and must then put the copies in order. A row that fits none of the three filters is lost, while the `CASE` can't lose a row. Prefer the `CASE`. Splitting is worth it only when the parts need different work, such as a join that only one of them uses.
