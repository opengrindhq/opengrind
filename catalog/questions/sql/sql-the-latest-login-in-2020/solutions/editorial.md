A library keeps one row for each login at its terminals. For each patron, we want the time of the latest login during 2020.

Here are five logins by three patrons, close to the edges of the year.

<figure data-figure="logins"></figure>

Finding the latest time is the easy half. The hard half is the edges: an afternoon login on 31 December 2020 counts, and one at the next midnight does not.

## Half-open range, then latest per patron

### Step 1: take the latest time

One row for each patron means `GROUP BY patron_id`. The latest time in each group is `MAX(logged_in_at)`. Step through what that gives on its own.

<figure data-figure="latest-ever"></figure>

Two of the three rows are wrong, because `MAX` looked at every year. The logins outside 2020 must go before the groups are made. That is a job for `WHERE`, which runs before `GROUP BY`.

### Step 2: find the start of the year

`logged_in_at` is text, so `WHERE` will compare text with text. That works here because every time is written the same way, with the largest unit first and a fixed number of digits.

<figure data-figure="start-line"></figure>

So the first test is `logged_in_at >= '2020-01-01'`. It keeps every login from the year's first moment on. We still need a test for the other edge.

### Step 3: find the end of the year

The tempting end is the last date: `BETWEEN '2020-01-01' AND '2020-12-31'`. It reads well, but look at where that end falls among the logins that passed the first test.

<figure data-figure="end-line"></figure>

The second test is `logged_in_at < '2021-01-01'`. A range like this is called half-open: it includes its start and stops just before its end. We never have to write the last moment of the year.

An end later on 1 January 2021 fails the other way. It lets the midnight login in, and patron 1 gets a time from 2021.

### Step 4: one row for each patron

Now the first idea works, because only the right rows reach it.

<figure data-figure="latest-in-year"></figure>

### The whole query

```sql
SELECT patron_id, MAX(logged_in_at) AS last_login
FROM terminal_logins
WHERE logged_in_at >= '2020-01-01' AND logged_in_at < '2021-01-01'
GROUP BY patron_id
ORDER BY patron_id;
```

`MAX` returns the stored text unchanged, so the time comes back exactly as it was written. `ORDER BY` is needed, because `GROUP BY` does not promise an order.

### In the interview

Say the two edges first: the first moment of 2020 is in, and the first moment of 2021 is out. Then write the filter.

Test the edges by hand. Try the last second of 2019, midnight on 1 January 2020, an afternoon login on 31 December, and midnight on 1 January 2021. Then try a patron with no login in 2020, and an empty table, which gives no rows. Two logins at the same time are no problem, because `MAX` still gives one value. `logged_in_at` is never NULL here. If it could be, both tests would fail to be true and the row would be dropped.

Without an index, the query reads every row once. An index is a sorted copy of some columns that lets the database jump to a value. With one on `logged_in_at`, it jumps to the start of 2020 and stops at the end, so it reads one year out of many.

At mid level, get both edges right and say why the last date is a bad end. At senior level, also suggest an index on `(logged_in_at, patron_id)`. It holds both columns the query needs, so the table itself is never read.

### Check yourself

1. In step 1, why do patrons 1 and 3 get the wrong time?
2. In step 2, why does a login at midnight on 1 January 2020 pass a test against `'2020-01-01'`?
3. In step 3, why does the end `'2020-12-31'` cut a login made that afternoon?
4. In step 4, why does patron 3 need no test of their own?

## Pick out the year, then latest per patron

We can also ask each login for its year. SQLite's `strftime` reads a time from text and gives back the part we name, and `'%Y'` names the year.

<figure data-figure="year-read"></figure>

```sql
SELECT patron_id, MAX(logged_in_at) AS last_login
FROM terminal_logins
WHERE strftime('%Y', logged_in_at) = '2020'
GROUP BY patron_id
ORDER BY patron_id;
```

The quotes round `'2020'` matter. `strftime` returns text, and in SQLite text never equals a number, so `= 2020` finds no rows.

This beats the main query when the table is small, since it is short and has no edges to get wrong. On a big table it is slower. The function must run on every row, so an index on `logged_in_at` can't jump to 2020.
