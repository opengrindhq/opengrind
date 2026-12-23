A company has one budget of 100000 pounds and two grades of candidate, seniors and juniors. It hires seniors first, cheapest first, until the next one doesn't fit. Then it hires juniors the same way with the money that is left.

<figure data-figure="candidates"></figure>

A query has no loop that hires one person and moves on. So "stop when the money runs out" has to become a test that each row can pass or fail on its own. The second difficulty is that the juniors' limit depends on who was hired in the first round.

## Running total within each grade, then the cutoff

### Give each row the cost so far

To judge one candidate, we need the cost of hiring everyone up to and including them. That is a running total: a sum that grows by one row at a time.

A window function computes it. It works out a value for each row from related rows, and it keeps every row. `PARTITION BY grade` gives seniors and juniors a list each. `ORDER BY salary, applicant_id` puts each list in hiring order, and `SUM(salary)` adds up from the top.

<figure data-figure="totals"></figure>

### Hire the seniors who fit

A senior is hired when their total is at most 100000. This test also handles the stop. A salary is a positive amount, so the total only grows down the list. Once one senior goes over, everyone after them is over too.

<figure data-figure="senior-round"></figure>

A `WHERE` can't see a window function in the same `SELECT`, because the database applies `WHERE` first. So we compute the total in a `WITH`, a named step, and filter in the step that reads it.

### Test the juniors against what is left

The tempting query reuses the same limit for both grades. It spends the seniors' money twice.

<figure data-figure="junior-round"></figure>

So the money left needs a step of its own, between the two rounds.

### Give a tie two totals

Two juniors here cost the same. If the window is ordered by salary alone, they share one total, because `SUM` with `ORDER BY` takes in every row that ties with the current one.

<figure data-figure="same-salary"></figure>

The statement says the lower `applicant_id` goes first, so we order by both columns. No two rows tie then. We also write `ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`, which says "from the first row to this one" outright.

### Keep a total that lands on the budget

The rule says "at most", so the test is `<=`. A `<` loses the candidate who uses the last pound.

<figure data-figure="exact-fit"></figure>

### Turn an empty sum into 0

The money left is the budget minus the `SUM` of the hired seniors' salaries. When no senior is hired, that `SUM` has no rows to add. It gives `NULL`, SQL's mark for a missing value, and every junior is lost.

<figure data-figure="empty-sum"></figure>

`COALESCE` returns its first value that isn't `NULL`. So `COALESCE(..., 0)` keeps a real sum as it is and turns an empty one into 0.

### Always return two rows

The last step counts the hires. A `GROUP BY grade` looks natural, but it can only make groups from rows it has. In the same table, it has no senior row.

<figure data-figure="no-seniors"></figure>

So we write one `SELECT` for each grade and join them with `UNION ALL`, which stacks one result under the other.

Here is the whole query.

```sql
WITH ordered AS (
  SELECT applicant_id, grade, salary,
         SUM(salary) OVER (
           PARTITION BY grade
           ORDER BY salary, applicant_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS running
  FROM applicants
),
senior_hires AS (
  SELECT salary FROM ordered
  WHERE grade = 'senior' AND running <= 100000
),
leftover AS (
  SELECT 100000 - COALESCE((SELECT SUM(salary) FROM senior_hires), 0) AS amount
),
junior_hires AS (
  SELECT salary FROM ordered
  WHERE grade = 'junior' AND running <= (SELECT amount FROM leftover)
)
SELECT 'senior' AS grade, (SELECT COUNT(*) FROM senior_hires) AS hired
UNION ALL
SELECT 'junior' AS grade, (SELECT COUNT(*) FROM junior_hires) AS hired;
```

On the first table it gives these counts.

<figure data-figure="counts"></figure>

### In the interview

Say the two ideas before you write. A running total turns "stop when the money runs out" into a test on each row. The juniors' limit is whatever the hired seniors leave.

Test it on small tables: two candidates on one salary at the cut, a total equal to the budget, a table where no senior fits, and an empty table. No column holds `NULL`, but the sum over no hired seniors does.

The query sorts the candidates once by grade, salary and `applicant_id`, then reads them in order. An index on those three columns hands them over already sorted, so the sort goes away. A mid-level answer gets both rounds and the tie right. A senior answer also says why one test is enough to stop, and what the index saves.

### Check yourself

- What does each row's running total stand for?
- Why does nobody after the first senior who is over the budget pass the test?
- Which limit do the juniors get?
- What total do two candidates on the same salary get when the window is ordered by salary alone?
- When would `<` and `<=` give different counts?
- What does `SUM` give when no senior is hired, and what would that do to the juniors?
- Why does `GROUP BY grade` lose a grade with no hires?

## Total up to each candidate, for each candidate

Without a window function, a subquery can work out the same total. For each candidate, it adds up the salaries of everyone in the same grade who comes no later in the order. That means a lower salary, or the same salary and an `applicant_id` that is no higher.

```sql
WITH senior_pref AS (
  SELECT a.salary AS salary,
         (SELECT SUM(b.salary) FROM applicants b
          WHERE b.grade = 'senior'
            AND (b.salary < a.salary OR (b.salary = a.salary AND b.applicant_id <= a.applicant_id))) AS upto
  FROM applicants a
  WHERE a.grade = 'senior'
),
senior_hires AS (
  SELECT salary FROM senior_pref WHERE upto <= 100000
),
leftover AS (
  SELECT 100000 - COALESCE((SELECT SUM(salary) FROM senior_hires), 0) AS amount
),
junior_pref AS (
  SELECT a.salary AS salary,
         (SELECT SUM(b.salary) FROM applicants b
          WHERE b.grade = 'junior'
            AND (b.salary < a.salary OR (b.salary = a.salary AND b.applicant_id <= a.applicant_id))) AS upto
  FROM applicants a
  WHERE a.grade = 'junior'
),
junior_hires AS (
  SELECT salary FROM junior_pref WHERE upto <= (SELECT amount FROM leftover)
)
SELECT 'senior' AS grade, (SELECT COUNT(*) FROM senior_hires) AS hired
UNION ALL
SELECT 'junior' AS grade, (SELECT COUNT(*) FROM junior_hires) AS hired;
```

It beats the window function only where the database has none. It adds up the list again for every candidate, so twice the candidates means about four times the work.
