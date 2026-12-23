A repair shop logs the moment each job is sent in. We want two numbers on one row: the jobs sent in on a weekend, and the jobs sent in on working days.

Here are six jobs from around one weekend. Three came on Friday, the last of them a second before midnight.

<figure data-figure="jobs"></figure>

The question is hard in two places. The clock tempts us to treat Friday night as the weekend, and a group with no jobs must still show 0.

## One pass with a conditional count for each total

### Step 1: find the day of the week

`submitted_at` is text, and nothing in it says Saturday. SQLite's `strftime` reads a date from text and gives back the part we ask for. The part `'%w'` is the day of the week, as a code from Sunday to Saturday.

<figure data-figure="day-code"></figure>

The code comes back as text, so we compare it with text: `IN ('0', '6')`. In SQLite, `IN (0, 6)` compares it with numbers. That matches nothing, and every weekend job is missed without an error.

The test must use the date and leave the clock alone. Step through what happens when the weekend starts on Friday evening instead.

<figure data-figure="friday-evening"></figure>

The day of the month is no help either. It fits one month and fails in the next.

<figure data-figure="month-end"></figure>

### Step 2: count two groups on one row

We now know each job's group, and we need two counts side by side. A `CASE` can look at each job and write a 1 only when the job belongs. One `CASE` for each group gives two columns, and `COUNT` turns each column into one number.

<figure data-figure="two-counts"></figure>

This is called conditional aggregation: a total that takes in only the rows passing a test. The database reads the table once and fills both counts as it goes.

### Step 3: keep the 0 for an empty group

Many people first reach for `GROUP BY`, with one group for each kind of day. It returns two lines instead of two columns. It also loses a line when a group has no jobs.

<figure data-figure="no-weekend"></figure>

There is one more trap. Adding up ones and zeros with `SUM` gives the same numbers as `COUNT` until the table is empty.

<figure data-figure="empty"></figure>

With no `GROUP BY`, a query of counts always returns exactly one row. So the empty table gives one row of zeros, as the task asks.

### The whole query

```sql
SELECT COUNT(CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 1 END) AS weekend_tasks,
       COUNT(CASE WHEN strftime('%w', submitted_at) NOT IN ('0', '6') THEN 1 END) AS working_tasks
FROM repair_jobs;
```

On our six jobs it gives the same two numbers we found by hand.

### In the interview

Say the rule back first: the date decides, so late on Friday is still a working day. Then ask what a group with no jobs should show.

Test the edges of the weekend: the last second of Friday, the first second of Saturday, the last second of Sunday and the first of Monday. Then try a table with no weekend job, and an empty table. `submitted_at` is never NULL here. If it could be, that job's code would be NULL, neither test would be true, and neither count would include it.

The query reads every row once, so its cost grows with the table. An index on `submitted_at` can't skip rows, because every job lands in one of the two counts. Day codes differ between databases: some start at 1 for Sunday, others start at Monday. Say you would check that before relying on 0 and 6.

At mid level, get the day test right and return 0 for an empty group. At senior level, also explain why `COUNT` is safe where `SUM` and `GROUP BY` are not. For a huge table, suggest keeping a count for each date and adding those up.

### Check yourself

1. In step 1, why does a job at 23:59:59 on Friday have a different code from one sent in a second later?
2. In step 1, why does the day number work in January and fail on the first of February?
3. In step 2, what does the `CASE` give for a job outside its group, and what does `COUNT` do with it?
4. In step 3, which line does `GROUP BY` lose, and why?
5. In step 3, what do `SUM` and `COUNT` each give on an empty table?

## Label each job, then count the labels

We can also split the work in two. A named query, `tagged`, gives each job a label. Two small queries then count one label each. The outer `SELECT` uses each small query as one of its columns, which puts both counts on one row.

<figure data-figure="labels"></figure>

```sql
WITH tagged AS (
  SELECT CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 'weekend' ELSE 'working' END AS kind
  FROM repair_jobs
)
SELECT (SELECT COUNT(*) FROM tagged WHERE kind = 'weekend') AS weekend_tasks,
       (SELECT COUNT(*) FROM tagged WHERE kind = 'working') AS working_tasks;
```

Each small query has no `GROUP BY`, so it still gives 0 when no job has its label.

The day rule is written once here, so it is easier to change. It beats the main query when the rule is long, such as one that also checks public holidays. The price is that the jobs are usually read twice, once for each count.
