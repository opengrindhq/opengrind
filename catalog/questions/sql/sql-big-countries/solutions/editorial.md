An atlas has one row for each country, with its land area and its population. We want the names of the big ones. Here are five countries. The pictures add commas to the numbers so they are easier to read.

<figure data-figure="wanted"></figure>

There is one table and one filter. The hard part is reading the rule exactly: a value on the threshold counts, and one measure is enough.

## Either measure reaches its threshold

A country is judged on two measures. We write a test for each, join the two into one, and keep the rows that pass.

### Write each test so the threshold counts

A first try is often `>`. Castow and Ostrel show what goes wrong.

<figure data-figure="thresholds"></figure>

`>` and `>=` differ on one value only, the threshold itself. A query with `>` can therefore look right on many tables, until a country sits exactly there.

### Join the tests so that one is enough

Each row now has two answers, and `WHERE` needs one. Two words can join them: `AND` and `OR`.

<figure data-figure="one-or-both"></figure>

The rule says "at least one of these is true", and that is what `OR` means. In everyday speech "or" can mean one but not both. In SQL a row that passes both tests passes `OR` too, so Wendral stays.

### Keep the rows and sort the names

The joined test goes in `WHERE`.

<figure data-figure="answer"></figure>

`WHERE` tests each country once, so a name can't come back twice. If no country passes, or the table is empty, the result has no rows. That needs no extra code.

Here is the whole query. In SQL the numbers have no commas.

```sql
SELECT region_label
FROM atlas_regions
WHERE land_km2 >= 500000 OR headcount >= 40000000
ORDER BY region_label;
```

### In the interview

Say the rule back first: at least means the threshold counts, and one measure is enough. Then write the query.

Test it on a few small rows: exactly on each threshold, one short on both, big by one measure, and big by both. Then try a table where no country is big, and an empty one. No column is `NULL` here. If `headcount` could be, a country with enough land would still stay, because `OR` needs only one true test. With too little land it would go, because the joined test would be `NULL`.

Without an index on the two measures, the query reads every row once. An index keeps a column's values in order, so the database can jump to the big ones. One on `land_km2` alone doesn't help, because the population test must still look at every row. With an index on each column, the database can look up each test and merge the rows it finds. That pays off only when few countries are big.

At mid level, get both thresholds and `OR` right the first time. At senior level, also explain why `OR` needs an index on each side, and when reading the whole table is still faster.

### Check yourself

1. Which two countries does `>` lose, and why does Tavik fail with `>=` too?
2. Which countries does `AND` lose, and what do they have in common?
3. Why does Wendral pass `OR` when both of its tests are true?
4. Why can't a name come back twice, and what comes back from an empty table?

## Two tests combined as a union

We can also give each test its own query and put the two lists together.

<figure data-figure="two-lists"></figure>

```sql
SELECT region_label
FROM atlas_regions
WHERE land_km2 >= 500000
UNION
SELECT region_label
FROM atlas_regions
WHERE headcount >= 40000000
ORDER BY region_label;
```

The `ORDER BY` comes once, at the end, and sorts the joined list. Removing repeats is safe here because no two countries share a name.

With no index on the two measures this reads the table twice and has repeats to remove, so the single filter is better. It can win on a large table with an index on each measure, in a database that uses only one index for a filter with `OR`. Each half can then use its own index.
