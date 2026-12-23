A bakery pays a year-end bonus of one week's wage. A baker gets it when their number is odd and their name does not begin with a capital M. Everyone else gets 0.

Take five bakers. Hana is an ordinary case. Omar has an even number, and Miles begins with a capital M. One baker typed the name in small letters, as mina. DeMarco has a capital M, but not at the start.

<figure data-figure="meet"></figure>

The hard part is the letter. The usual ways to look for an M also catch mina or DeMarco.

## Odd number and first letter test

### Step 1: test the number

The rule has two halves, so we write a test for each. The number is the easier one. `%` gives the remainder, which is what is left after a division.

<figure data-figure="odd-test"></figure>

Every `baker_no` is a positive whole number, so the remainder is always 0 or 1.

### Step 2: test the first letter, and only that

Many people reach for `LIKE 'M%'`, the usual way to ask how a text begins. Watch what it does to mina, then see two other ways to look for the M.

<figure data-figure="find-m"></figure>

In SQLite, `LIKE` ignores case for the letters A to Z, while `=` does not. The rule names one place, the first letter, and one letter, the capital M. `substr(given_name, 1, 1)` starts at place 1 and takes 1 letter, and `= 'M'` compares it with the capital. We want bakers who are *not* caught, so the query uses `<> 'M'`.

### Step 3: turn two tests into one bonus

A `CASE` expression picks a value for each row. It gives the value after `THEN` when its test is true, and the value after `ELSE` when it isn't.

<figure data-figure="both-tests"></figure>

Without the `ELSE`, Omar and Miles get NULL, which means "no value". The task asks for 0, a real number, so NULL is a wrong answer.

### Step 4: keep every baker

Two tests on a row look like a job for `WHERE`. Compare the rows that come back.

<figure data-figure="keep-all"></figure>

`WHERE` decides which rows stay. `CASE` decides what a row shows. This task changes what a row shows, so the tests go in `SELECT`.

### The whole query

```sql
SELECT baker_no,
       CASE WHEN baker_no % 2 = 1 AND substr(given_name, 1, 1) <> 'M'
            THEN weekly_wage
            ELSE 0
       END AS bonus
FROM bakers
ORDER BY baker_no;
```

### In the interview

Say first that each bonus depends only on its own row, so there is nothing to join or group. Then ask whether a small m counts as an M. That question decides which text test you can use.

Test these by hand:

- an odd-numbered baker whose name begins with a small m, who is paid;
- a name with a capital M in the middle, who is paid if the number is odd;
- an even-numbered baker, who gets a 0 and not a NULL;
- an empty table, which returns no rows.

Names are never NULL here. If one were, `<> 'M'` would give NULL, which is not true, so that baker would fall to the `ELSE` and get 0. Ask whether that is wanted.

The query reads each row once and returns every row, so an index on the name can't skip any. `baker_no` is the primary key, so SQLite can read the rows in that order without a sort.

A mid-level answer has both tests, the `ELSE`, and a small m tried by hand. A senior answer also says that case rules differ between databases. In some, `=` ignores case by default, so mina would be caught there too and the comparison must be made case-sensitive.

### Check yourself

1. In step 1, what does `baker_no % 2` give for Omar, and what does that decide?
2. In step 2, which baker does `LIKE 'M%'` catch by mistake, and which does `instr` catch?
3. In step 3, what do Omar and Miles get if you leave out the `ELSE`?
4. In step 4, how many rows does the `WHERE` version return, and who is missing?

## Case-sensitive prefix pattern

SQLite has a second pattern test, `GLOB`, which tells small letters from capitals. It can replace the `substr` test, as long as you use its own wildcard, the sign that stands for any text.

<figure data-figure="star"></figure>

```sql
SELECT baker_no,
       CASE WHEN baker_no % 2 = 1 AND given_name NOT GLOB 'M*'
            THEN weekly_wage
            ELSE 0
       END AS bonus
FROM bakers
ORDER BY baker_no;
```

It reads the same rows and costs the same. A pattern is handier when the start is longer than one letter, such as `'Mac*'`. But few databases have `GLOB`, while nearly all can take the first letter of a text. Prefer the first-letter test unless you know the query will stay in SQLite.
