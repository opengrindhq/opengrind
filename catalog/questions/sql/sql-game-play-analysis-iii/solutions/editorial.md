A board-game cafe has one row for each guest and evening. Beside every evening, we want all the games that guest has finished so far.

<figure data-figure="evenings"></figure>

Each answer is a sum over several rows, and each row needs a different set of them. The hard part is picking the set: this guest's evenings, up to and including this one.

## Total per guest in date order

### Keep every evening

To add up each guest's games, `GROUP BY guest_tag` comes to mind first. It adds the right games, but it leaves one row for each guest.

A window function computes a value from related rows and keeps every row. `SUM(games_played) OVER (...)` is one, and `PARTITION BY guest_tag` says which rows are related: those of the same guest.

<figure data-figure="keep-rows"></figure>

The rows are all there now, but each one has the guest's full total. We still have to leave out the later evenings.

### Stop at the current evening

"Later" needs an order. `ORDER BY night_day` inside `OVER` puts each guest's evenings in date order. The dates are text, but year, month, day sorts correctly as text.

Then we say which rows of the list to add. This is the frame: `ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW` means from the list's first row to this one.

<figure data-figure="so-far"></figure>

A sum that grows down a list like this is called a running total. Evenings with no row need no special rule, since they have no games to add.

### Order by the date, not the row number

`night_id` looks like a natural order too. It gives the order the rows were stored, and that can differ from the dates.

<figure data-figure="stored-order"></figure>

Only `night_day` says which evening came first, so that is the column to order by.

### Keep the guests apart

It is easy to write the date order and forget the split. Then the evenings are one long list, and the sum runs down everyone's rows.

<figure data-figure="mixed"></figure>

`PARTITION BY guest_tag` fixes it: the sum never leaves the guest's own list.

### Include the evening itself

The task says "up to and including". A frame that ends at `1 PRECEDING`, the row before, misses that. A first evening then has no rows to add, and `SUM` of no rows is `NULL`.

<figure data-figure="own-evening"></figure>

Ending the frame at `CURRENT ROW` puts the evening's own games back.

### Sort the result

One `ORDER BY` is left to write, at the end of the query. It does a different job from the one inside `OVER`.

<figure data-figure="answer"></figure>

Here is the whole query.

```sql
SELECT guest_tag,
       night_day,
       SUM(games_played) OVER (
         PARTITION BY guest_tag
         ORDER BY night_day
         ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS games_to_date
FROM game_nights
ORDER BY guest_tag, night_day;
```

### In the interview

Say the set of rows first: same guest, date up to and including this one. Then write each part of `OVER` and say which half of that sentence it covers.

Test it on small tables. Try two guests on the same dates, rows stored out of date order, a guest with one evening, an evening with 0 games, and an empty table. No column holds `NULL` here. If `games_played` could, `SUM` would skip it.

If you leave the frame out, the default also ends at the current row, but it takes in every row with the same date. A guest has one row a day, so the answer is the same here. With two rows a day it would differ.

The query reads the table once and sorts it by guest and date. An index on `guest_tag` and `night_day` holds the rows in that order already, so it can save the sort. The `UNIQUE` rule makes that index in most databases. A mid-level answer gets the split, the order and the frame right. A senior answer also explains the default frame and what the index saves.

### Check yourself

- Why does `GROUP BY guest_tag` not give the answer, even though it adds the right games?
- With `PARTITION BY` and no `ORDER BY` inside `OVER`, what does each row show?
- Which rows does the frame add for a guest's second evening?
- When does ordering by `night_id` give a wrong total?
- What does a guest with one evening get if the frame stops at the row before?
- Why does the query need an `ORDER BY` at the end as well?

## Look up earlier evenings for each row

We can also write the set of rows as a plain `WHERE`. For each row, a subquery reads `game_nights` again and adds the games of the evenings that pass two tests.

<figure data-figure="lookup"></figure>

The outer row is `a`, and the rows the subquery reads are `b`.

```sql
SELECT a.guest_tag AS guest_tag,
       a.night_day AS night_day,
       (SELECT SUM(b.games_played)
        FROM game_nights b
        WHERE b.guest_tag = a.guest_tag
          AND b.night_day <= a.night_day) AS games_to_date
FROM game_nights a
ORDER BY a.guest_tag, a.night_day;
```

Each test guards against a slip we saw. Without the guest test, other guests' games come in. With `<` in place of `<=`, the evening itself is lost.

It works in a database with no window functions, and it suits a question about a few rows. For the whole table it does more work. A guest's first evening is read again for every later one, so a guest with twice the evenings costs about four times as much. An index on `guest_tag` and `night_day` finds the rows quickly, but they are still added again each time.
