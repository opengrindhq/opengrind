A school wants the class of each pupil's highest mark. Here are three pupils and the row each one should give.

<figure data-figure="marks-by-hand"></figure>

The hard part is choosing one row for each pupil. A tie must not give two rows, and a missing mark must never be the one we choose.

## Rank each pupil's marks and keep the first

### Keep the class and the mark together

The first idea is to group by pupil, then take the smallest class and the highest mark. That goes wrong when the two come from different rows.

<figure data-figure="apart"></figure>

So we need to choose a whole row. That means putting each pupil's rows in order and taking the first.

### Drop the missing marks

A `NULL` can't be anyone's best mark, so we remove those rows before we order anything. The test is `IS NOT NULL`. Comparing with `<> NULL` is never true, so it would remove every row.

<figure data-figure="real-only"></figure>

### Put each pupil's marks in order

A window function computes a value for each row from a group of related rows, and it keeps every row. `PARTITION BY pupil_id` makes one group for each pupil. `ORDER BY mark DESC` inside `OVER` puts the highest mark first.

Two functions can number the list. They differ when two marks are equal.

<figure data-figure="two-numberings"></figure>

The rule for a tie is the smaller `class_id`, so we write it as the second sort. Without it, `ROW_NUMBER` may put either class first, and the result can change from run to run.

### Keep the first of each list

`WHERE` can't see the number, because the database applies `WHERE` before it computes window functions. So we number the rows in an inner query and filter in the outer one.

<figure data-figure="first-of-list"></figure>

### What the first filter saved us from

Databases differ on where a `NULL` sorts. SQLite puts it last when the order is descending, so the query looks right without the filter. It works for a pupil who also has a real mark, and fails for one who has none.

<figure data-figure="filter-forgotten"></figure>

PostgreSQL puts `NULL` first when the order is descending. There, every pupil with a missing mark would get the wrong row. The filter is right in both.

Here is the whole query.

```sql
SELECT pupil_id, class_id, mark
FROM (
  SELECT pupil_id, class_id, mark,
         ROW_NUMBER() OVER (
           PARTITION BY pupil_id
           ORDER BY mark DESC, class_id) AS rn
  FROM pupil_marks
  WHERE mark IS NOT NULL
) AS ranked
WHERE rn = 1
ORDER BY pupil_id;
```

### In the interview

Say the rule first: one whole row for each pupil, the highest real mark, and the smaller class on a tie. Then name the function, and say why `RANK` can return a pupil twice.

Test it on small tables:

- a pupil with the top mark in two classes
- a pupil whose best mark is in their highest class id
- a pupil with a `NULL` beside a real mark, and one with only `NULL` marks
- an empty table, which gives no rows

The query reads the table once and sorts the real marks by pupil, mark and class. An index, a sorted copy of some columns, on `(pupil_id, mark DESC, class_id)` can remove that sort. The query still reads every entry.

A mid-level answer gets the tie and the `NULL` marks right. A senior answer also says where `NULL` sorts and what the index saves.

### Check yourself

- Why can `MIN(class_id)` and `MAX(mark)` give a row that isn't in the table?
- Which pupil disappears when the `NULL` marks are dropped, and why is that right?
- A pupil has the top mark in two classes. What does `RANK` give them, and what does `ROW_NUMBER` give them?
- Why does the filter on the number sit in an outer query?
- Without the `NULL` filter, which pupils come back wrongly?

## Find the top mark, then the smallest class with it

`MIN` and `MAX` do work when we use them one after the other. First find each pupil's top mark. Then look only at the rows that have it, and take the smallest class.

<figure data-figure="match-top"></figure>

The `NULL` marks need no filter here, because the join drops them.

```sql
SELECT m.pupil_id,
       MIN(m.class_id) AS class_id,
       t.top_mark AS mark
FROM pupil_marks AS m
JOIN (
  SELECT pupil_id, MAX(mark) AS top_mark
  FROM pupil_marks
  GROUP BY pupil_id
) AS t ON t.pupil_id = m.pupil_id AND m.mark = t.top_mark
GROUP BY m.pupil_id, t.top_mark
ORDER BY m.pupil_id;
```

It helps where window functions are missing. It reads the table twice, and it only works because one column decides the tie. To return more columns of the chosen row, ranking is easier.
