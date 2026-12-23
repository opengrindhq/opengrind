A bike-share depot splits its staff into crews. Each member should see how many people are in their crew. Here is a small depot with three crews.

<figure data-figure="meet"></figure>

Counting a crew is easy. The hard part is where the number goes: it belongs to the whole crew, but every member needs it on their own row.

## Count each crew alongside every row

### Group the members first

`GROUP BY` is the usual way to count, so try it.

<figure data-figure="merged"></figure>

The counts are the ones we need. The members are not there any more, because a group gives one row, whatever went into it.

Adding `member_id` to the `SELECT` doesn't bring them back. A crew's row has room for one id, and HARBOR has three. SQLite picks one of them. Most databases refuse the query.

### Count over the crew and keep the rows

We want the same count without the merging. A window function does that. It works out a value for each row from a set of related rows, called its window, and it returns every row.

`COUNT(*)` becomes a window function when `OVER` follows it. `PARTITION BY crew_code` says which rows are related: the ones with the same crew code.

<figure data-figure="side-by-side"></figure>

Six members go in and six rows come out. A member alone in a crew needs no special rule, because the window always holds the member's own row.

Here is the whole query.

```sql
SELECT member_id,
       member_name,
       COUNT(*) OVER (PARTITION BY crew_code) AS crew_size
FROM crew_members;
```

It returns what we wanted at the start.

<figure data-figure="returned"></figure>

### Leave the order out

Many window functions need an `ORDER BY` inside `OVER`, such as the ones that rank rows. It is easy to add one here out of habit.

<figure data-figure="running"></figure>

That is a running count. It is useful for "how many had joined so far", but it is not a crew's size. If you want the output sorted, put `ORDER BY` at the end of the query, outside `OVER`.

### In the interview

Say first that the output has one row for each member, so nothing may merge the rows. Then say that the count includes the member, and name the window function.

Test small tables by hand: a crew of one, two members with the same name in one crew, everyone in one crew, and an empty table. No column is NULL here. If `crew_code` could be NULL, `PARTITION BY` would put all the members without a crew in one list and count them as a crew. Ask what they should show.

The query reads the table once. The database usually sorts the rows by crew to build the lists. An index on `crew_code`, a sorted copy of that column, can save the sort. If it also holds the other two columns, the table itself is never read.

At mid level, keep every row and count each crew correctly. At senior level, also explain what `ORDER BY` inside `OVER` changes, and what a NULL crew code would do.

### Check yourself

1. `GROUP BY crew_code` gives the right sizes. Why is it not the answer?
2. Which rows does Tess's window hold, and why is the size not 0?
3. Why do all the members of HARBOR get the same number?
4. What does the first member of a crew get if you add `ORDER BY member_id` inside `OVER`?

## Count the crew for each member

You can also ask the table once for each member: how many rows have my crew code? A query inside the `SELECT` does this. It is called a correlated subquery, because it uses a value from the row outside it.

<figure data-figure="one-at-a-time"></figure>

```sql
SELECT m.member_id,
       m.member_name,
       (SELECT COUNT(*)
        FROM crew_members o
        WHERE o.crew_code = m.crew_code) AS crew_size
FROM crew_members m;
```

The table appears twice, so each copy gets a short name: `m` is the member we count for, and `o` is the row being tested.

This approach works in old databases that have no window functions. It costs more: without an index on `crew_code`, it reads the whole table again for every member. With the index, each count still walks through the member's whole crew, so big crews stay slow. The window function counts each crew once.

### Don't join to the others

A join can also bring a crew's members together. It is tempting to leave the member out of their own matches, then add one at the end.

<figure data-figure="partners"></figure>

A `LEFT JOIN` would keep Tess. It is simpler to let each member match their own row, as the subquery does. Then every member has at least one match, and there is nothing to add.

### Count rows, not names

A member is a row, not a name. So count the rows.

<figure data-figure="names"></figure>
