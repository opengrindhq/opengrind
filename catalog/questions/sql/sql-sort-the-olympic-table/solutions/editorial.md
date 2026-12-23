A regional games stores one row for each nation, with its gold, silver and bronze counts. We want those rows in medal table order.

<figure data-figure="medals"></figure>

Sorting by golds is a start, but nations share golds. The work is deciding what happens in a tie, and then in the tie that is still left.

## Sort by golds, silvers, bronzes, then name

### Put the most golds first

We need every row and all four columns, so `SELECT` and `FROM` change nothing. The only clause that does any work is `ORDER BY`.

A column named in `ORDER BY` is a sort key. The first key is `golds`. SQL sorts from smallest to largest unless told otherwise, so we write `DESC`, short for descending, after it.

<figure data-figure="first-key"></figure>

Golds are never added to silvers or bronzes. A nation with one gold stays below a nation with three, whatever else it won.

### Settle the ties one key at a time

`ORDER BY` takes a list of keys, separated by commas. The database compares two rows on the first key. Only when they are equal does it look at the next one. So we list the keys in the order the statement gives them, and each one works inside the tie the last one left.

<figure data-figure="tie-shrinks"></figure>

The tie goes from four nations to three, then two, then none.

### Keep the bronzes key

It is easy to go from silvers straight to the name. Here is that query's result beside the right one.

<figure data-figure="skipped-bronzes"></figure>

### End on a key that can't tie

Two nations can match on all three counts. SQL promises nothing about rows that are equal on every key.

<figure data-figure="skipped-name"></figure>

`nation` is the primary key, so no two rows share it. A sort that ends on a unique column always gives one fixed order.

### Write DESC after each count

Another common slip is to write `DESC` once, at the end, and expect it to cover the whole list.

<figure data-figure="direction"></figure>

So each count gets its own `DESC`. The name needs none. We write `ASC`, for ascending, only to make the choice plain.

```sql
SELECT nation, golds, silvers, bronzes
FROM national_medals
ORDER BY golds DESC, silvers DESC, bronzes DESC, nation ASC;
```

On the same rows it returns this. The column on the right names the key that put each row below the one above it.

<figure data-figure="placed"></figure>

### In the interview

Say the four keys in order before you write them, with the direction of each. Then say why the name is there: without it, two nations with identical counts have no fixed order.

Test it on small tables. Try two nations tied on golds, two tied on golds and silvers, and two with identical counts. Add a nation with no medals, and try an empty table. No count can be `NULL` here. If one could, ask where it should go, because databases differ on whether `NULL` sorts first or last.

The query reads every row once and sorts them. There is no join and no filter. An index is a stored copy of some columns, kept in sorted order. One on `(golds DESC, silvers DESC, bronzes DESC, nation)` lets the database read the rows already sorted. It saves the sort, not the reading.

A mid-level answer gets the keys and their directions right. A senior answer also explains why the last key must be unique, and what the index saves.

### Check yourself

- Why does a nation with one gold and many silvers stay below a nation with three golds?
- When does the database look at the second key?
- Which rows change places when the bronzes key is left out?
- Why does the sort end on `nation` and not on `bronzes`?
- In `ORDER BY golds, silvers, bronzes DESC`, which way does `golds` run?
