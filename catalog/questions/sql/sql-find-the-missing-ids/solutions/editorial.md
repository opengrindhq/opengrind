A ferry line numbers its tickets from 1. Some numbers have no row in the table, and we want to list them. Here are the three tickets we follow through the whole story: 2, 3 and 6.

<figure data-figure="the-table"></figure>

The hard part is that the numbers we want are nowhere in the table. A `WHERE` can only keep or drop rows that exist.

## Count from 1 to the highest ticket and keep the gaps

### Try the number after each ticket

A gap starts just after a ticket. So a first idea is to add one to each `ticket_no` and return the result when no row has it.

<figure data-figure="next-door"></figure>

This finds one number per gap, however long the gap is. With tickets 2 and 40 it returns 3 and loses the other 36. It also never looks below the first ticket.

### Make every number first

The table can't show us 5, so we need a list that can. We make every number from 1 to the highest ticket, whether it has a ticket or not.

A recursive common table expression (CTE) can count. It is a named query that reads its own rows. Its base case runs once and gives the first row. Its recursive step reads the row it made last and makes the next one.

```sql
WITH RECURSIVE seq(n) AS (
  SELECT 1
  UNION ALL
  SELECT n + 1 FROM seq
  WHERE n < (SELECT MAX(ticket_no) FROM ferry_tickets)
)
```

We call the list `seq`, short for sequence, and its one column `n`.

<figure data-figure="counting"></figure>

The `WHERE` tests the old number, not the new one. The last number that passes is 5, and it makes 6. So the list ends exactly on the highest ticket.

### Drop the numbers that have a ticket

Now the table can help. A number is missing when no row has it as `ticket_no`, and `NOT IN` checks just that. Keeping the rows that have no match in another table is called an anti-join.

<figure data-figure="keep-missing"></figure>

Both 4 and 5 come back now, because each is a row of its own in `seq`.

### Start at 1, not at the lowest ticket

It is easy to write `MIN(ticket_no)` as the base case, to match the `MAX(ticket_no)` at the other end. Here are both lists.

<figure data-figure="where-to-start"></figure>

The task counts from 1, so the base case is 1. If the lowest ticket is 1, both lists are the same, which is why this mistake passes the example.

### Start only when there is a ticket

One case is left: an empty table. The recursive step stops at once, because `MAX` gives NULL and `1 < NULL` is not true. But the base case has already run.

<figure data-figure="no-tickets"></figure>

So the base case gets a condition of its own, `WHERE EXISTS`. With no tickets it gives no row, and the recursive step has nothing to add to.

### The whole query

```sql
WITH RECURSIVE seq(n) AS (
  SELECT 1 WHERE EXISTS (SELECT 1 FROM ferry_tickets)
  UNION ALL
  SELECT n + 1 FROM seq
  WHERE n < (SELECT MAX(ticket_no) FROM ferry_tickets)
)
SELECT n AS missing_no
FROM seq
WHERE n NOT IN (SELECT ticket_no FROM ferry_tickets)
ORDER BY n;
```

### In the interview

Say first that the missing numbers are not in the table, so the query has to make them. Then say where the list starts and where it ends.

Test an empty table, a lowest ticket above 1, a gap of several numbers, and a table with no gap. A single ticket is a good small case: ticket 5 alone gives 1 to 4.

`NOT IN` has a trap with NULL. If the column held one NULL, `NOT IN` would never be true, and nothing would come back. Here `ticket_no` is the primary key and never NULL, so it is safe. On other columns, use `NOT EXISTS`.

The list has one row for each number up to the highest ticket. So the work grows with that number, not with the count of tickets. Each check is a quick lookup in the primary key's index, not a scan of the table.

Ask which database you are writing for. Some limit how many rounds a recursive query may run, and some have a function that makes a list of numbers, such as `generate_series` in PostgreSQL.

A mid-level candidate makes the list and handles a long gap. A senior candidate also handles the empty table unprompted, explains the NULL trap, and says what a very high ticket number costs.

### Check yourself

1. Why can't a `WHERE` on `ferry_tickets` alone return 5?
2. Which two missing numbers does the "one past each ticket" query lose, and why each?
3. What does the recursive step do when `n` is 6?
4. Which numbers does `NOT IN` drop from the list?
5. What goes missing when the list starts at `MIN(ticket_no)`?
6. What does an empty table return without `WHERE EXISTS`?
