A choir keeps one row for each member, with the email address that member gave. We want every address that two or more members gave, once each, in lower case. This small table holds every case we need.

<figure data-figure="members"></figure>

Counting rows is easy. The hard part is deciding when two rows hold the same address: spellings that differ only in capitals do, and two missing addresses don't.

## Group by lower-cased address, keep groups with more than one row

### Set aside the missing addresses

`NULL` means we don't know the value. A row with no address can't be a copy of another row, so it has no part in the count. `WHERE` runs first and drops those rows.

<figure data-figure="with-address"></figure>

Write the test as `IS NOT NULL`. A comparison such as `mail_address <> NULL` is never true, so it would drop every row.

### Group the rows by address

Now we want a count for each address. `GROUP BY` puts the rows with equal values in one group, and `COUNT(*)` counts the rows in it. The first try groups by the column as it is.

<figure data-figure="as-spelled"></figure>

The database sees three different texts where we see one address. So we make the texts equal first: `lower()` turns capitals into small letters, and we group by its result.

<figure data-figure="lower-case"></figure>

The three spellings now share a group. The result has to be in lower case too, so we select the same `lower(mail_address)`. Some databases ignore case by default when they compare text; with `lower()` the query doesn't depend on that setting.

### Keep the groups that repeat

An address repeats when its group has more than one row. `WHERE` can't test that, because it runs before the groups exist. `HAVING` is the filter that runs on groups.

<figure data-figure="big-enough"></figure>

We don't need `DISTINCT` here. A group gives one row, whether it holds two members or twenty.

### What if we leave WHERE out?

`NULL = NULL` is not true, so it's easy to think that missing addresses take care of themselves. `GROUP BY` works differently: it puts all the `NULL` rows in one group.

<figure data-figure="null-group"></figure>

The example in the question has a single missing address, so it doesn't show this mistake. A table with two of them does.

Here is the whole query.

```sql
SELECT lower(mail_address) AS address
FROM choir_members
WHERE mail_address IS NOT NULL
GROUP BY lower(mail_address)
HAVING COUNT(*) > 1;
```

### In the interview

Before you write, say what makes two rows the same address: ignore case, and leave out the rows with no address. Then say that you will group by the address and keep the groups with more than one row.

Test it on small tables. Try one address on three rows, two spellings of one address, two rows with `NULL`, and a table where nothing repeats. The last one should return no rows.

The query reads the whole table once, and grouping needs a sort or a hash table, a lookup that holds one count for each address. An index on `mail_address` is in the order of the raw spellings, so it doesn't help this grouping. An index on `lower(mail_address)` holds equal addresses side by side, so the database can count them without a sort.

At mid level, get the lower case and the `NULL` rows right. At senior level, also explain why `GROUP BY` and `=` treat `NULL` differently, and how to stop new repeats: a unique index on `lower(mail_address)`, once the old ones are cleaned up.

### Check yourself

1. Why do the rows with `NULL` have to go before the groups are made?
2. What does grouping by `mail_address` return for the three spellings, and why?
3. Why does the count belong in `HAVING` and not in `WHERE`?
4. An address is on three rows. Why does it come back only once?
5. Without `WHERE`, which extra row appears when two members have no address?

## Pair up matching rows, then remove repeats

We can also ask, for each member, whether another member has the same address. That is a self-join: the table joined to itself, with two names, `a` and `b`. The test `a.singer_id <> b.singer_id` stops a row from matching itself.

<figure data-figure="pairs"></figure>

The `NULL` rows drop out without a `WHERE`, because `=` is never true for them. `DISTINCT` is needed, though. Without it, an address comes back once for every match.

```sql
SELECT DISTINCT lower(a.mail_address) AS address
FROM choir_members a
JOIN choir_members b
  ON lower(a.mail_address) = lower(b.mail_address)
 AND a.singer_id <> b.singer_id;
```

Grouping is the better answer to this question. An address on 1,000 rows makes 999,000 pairs, and `DISTINCT` then throws almost all of them away. The self-join is useful when you need to see the matching members side by side.
