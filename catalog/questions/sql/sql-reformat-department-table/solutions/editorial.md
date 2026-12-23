A garden centre stores its takings one figure to a row. We want one row for each department, with the twelve months side by side.

Follow a small table with two departments, Bulbs and Plants, and figures for three months.

<figure data-figure="rows-to-columns"></figure>

The question is hard because the two Plants figures sit in different rows, and the answer needs both in one row. Turning rows into columns like this is called a **pivot**.

## One column per month, taken from the group

### Step 1: give each month a column

A row holds its month as a value, but the answer has a column for each month. We make a column with a `CASE`, which picks a value by a test. For January it is `CASE WHEN month_no = 1 THEN revenue END`. It has no `ELSE`, so a row from any other month gives NULL.

<figure data-figure="spread"></figure>

### Step 2: fold each department into one row

Every figure is now in the right column, but there is still one row for each figure. `GROUP BY department` puts a department's rows in one group, and each group gives one output row.

It's tempting to stop there and leave the `CASE` as it is. Step through what that does, then the fix.

<figure data-figure="fold"></figure>

A group holds several rows, so each column needs an **aggregate**, a function that turns many values into one. Without one, SQLite picks a row for us, and many other databases refuse to run the query. `MAX` looks at all the rows and skips NULL. It never has to choose between two figures, because a department has at most one row for each month.

### Step 3: leave an empty month empty

Bulbs has no January row. Some people add `ELSE 0` to tidy up the NULLs, but zero and "no figure" mean different things.

<figure data-figure="empty-month"></figure>

So leave the `ELSE` out, and don't wrap the column in `COALESCE(..., 0)` either.

### Step 4: don't filter the rows

The `CASE` chooses the month, so the query needs no `WHERE`. A filter removes a row from every column at once, and it can remove a whole department.

<figure data-figure="no-filter"></figure>

A `HAVING COUNT(*) > 1` loses departments too. It would drop Bulbs, which has a single figure but still belongs in the answer.

### The whole query

Write the same `CASE` for all twelve months, name each column, and sort by department.

```sql
SELECT department,
       MAX(CASE WHEN month_no = 1 THEN revenue END) AS jan,
       MAX(CASE WHEN month_no = 2 THEN revenue END) AS feb,
       MAX(CASE WHEN month_no = 3 THEN revenue END) AS mar,
       MAX(CASE WHEN month_no = 4 THEN revenue END) AS apr,
       MAX(CASE WHEN month_no = 5 THEN revenue END) AS may,
       MAX(CASE WHEN month_no = 6 THEN revenue END) AS jun,
       MAX(CASE WHEN month_no = 7 THEN revenue END) AS jul,
       MAX(CASE WHEN month_no = 8 THEN revenue END) AS aug,
       MAX(CASE WHEN month_no = 9 THEN revenue END) AS sep,
       MAX(CASE WHEN month_no = 10 THEN revenue END) AS oct,
       MAX(CASE WHEN month_no = 11 THEN revenue END) AS nov,
       MAX(CASE WHEN month_no = 12 THEN revenue END) AS dec
FROM garden_takings
GROUP BY department
ORDER BY department;
```

On the running example it gives two rows and thirteen columns.

<figure data-figure="whole-year"></figure>

### In the interview

Say first that one output row is built from several table rows, so you will group by department. Then say that a month with no row must show NULL, not zero.

Test four small tables by hand: a department with one figure, one with gaps, one with all twelve months, and an empty table. Check December, because the last column is the easiest to leave out.

The query reads the table once and fills all twelve columns in that pass. Joining the table to itself once for each month would read it twelve times. The primary key's index starts with `department`, so the database can read the rows already grouped and skip a sort.

At mid level, get the `CASE`, the aggregate and the NULLs right. At senior level, also say why `MAX` is safe: the primary key allows one row for each department and month. Then point out that the columns are fixed when the query is written. New values, such as a second year, need new columns or a query built by a program.

### Check yourself

1. In step 1, what does the February `CASE` give for the January row, and why?
2. In step 2, why does the `CASE` alone lose one of the two Plants figures?
3. In step 3, what would a zero in the January cell for Bulbs claim?
4. In step 4, why does Ferns lose its whole row, and not just its December cell?

## One column per month, summed

`SUM` works in place of `MAX`. It also skips NULL, and a sum over nothing but NULLs is NULL, so an empty month stays empty. Each column has at most one figure for a department, and the sum of one figure is that figure.

```sql
SELECT department,
       SUM(CASE WHEN month_no = 1 THEN revenue END) AS jan,
       SUM(CASE WHEN month_no = 2 THEN revenue END) AS feb,
       SUM(CASE WHEN month_no = 3 THEN revenue END) AS mar,
       SUM(CASE WHEN month_no = 4 THEN revenue END) AS apr,
       SUM(CASE WHEN month_no = 5 THEN revenue END) AS may,
       SUM(CASE WHEN month_no = 6 THEN revenue END) AS jun,
       SUM(CASE WHEN month_no = 7 THEN revenue END) AS jul,
       SUM(CASE WHEN month_no = 8 THEN revenue END) AS aug,
       SUM(CASE WHEN month_no = 9 THEN revenue END) AS sep,
       SUM(CASE WHEN month_no = 10 THEN revenue END) AS oct,
       SUM(CASE WHEN month_no = 11 THEN revenue END) AS nov,
       SUM(CASE WHEN month_no = 12 THEN revenue END) AS dec
FROM garden_takings
GROUP BY department
ORDER BY department;
```

The two queries differ only if a department could have two rows for one month. `MAX` would then keep the larger figure, and `SUM` would add them. Choose `SUM` if the table might one day hold several takings a month and you want the total. With this primary key, either is right.
