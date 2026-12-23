A ferry line pays its crews every month, one pay slip for each crew member. For each month and crew we want one word: was the crew's average pay above, below or the same as the company average of that month?

Take eight slips over two months.

<figure data-figure="meet"></figure>

Two averages meet in one row here, and they come from different sets of slips. The crew's average uses the crew's own slips. The company average uses every slip of the month. The hard part is building the second one from the right slips.

## Company average per month, joined back

### Step 1: one company average for each month

We start with the company average, because every crew is compared with it. `GROUP BY pay_month` puts the slips of a month into one bucket, and `AVG` gives one number for each bucket.

<figure data-figure="month-figure"></figure>

It is tempting to skip the grouping and take one average over the whole table. Run both on the same crews. Here `crew_avg` is the average of the crew's own slips in the month; step 4 builds it.

<figure data-figure="one-for-all"></figure>

Pay went up in April, so three of the five verdicts go wrong with one average for all. The month has to be the grouping key.

### Step 2: average the slips, not the crews

There is a second tempting shortcut. We need each crew's average anyway, so why not average those to get the company's?

<figure data-figure="slips-or-crews"></figure>

The two ways agree when every crew has the same number of slips, as in the question's example. They can differ as soon as one crew is bigger. The statement counts each slip once, so the company average must come from the slips.

### Step 3: join the average back to the slips

The monthly averages now sit in a small table of their own, with one row a month. A join on `pay_month` brings each one back to the slips it belongs to.

<figure data-figure="attach"></figure>

Every slip has a month, and each month has exactly one average. So the join keeps the same eight slips and adds one column.

### Step 4: one row for each month and crew

Now we group again, this time by month and crew, and average each group's pay.

<figure data-figure="crew-average"></figure>

We list `c.company_avg` in the `GROUP BY` too. It has one value in a whole month, so it never splits a group. It is there because many databases refuse a selected column that is neither grouped nor aggregated.

A crew with no slips in a month has no rows to group, so it gets no row. That is what the statement asks for.

### Step 5: three branches for the verdict

A `CASE` compares the two averages in each row. Watch the two April crews.

<figure data-figure="verdict"></figure>

A tie needs its own word. We test for greater, then for less, and what is left is equal.

### The whole query

The inner query is step 1. The outer query joins, groups, compares and sorts by month and then crew.

```sql
SELECT p.pay_month AS pay_month,
       p.crew_group AS crew_group,
       CASE WHEN AVG(p.monthly_pay) > c.company_avg THEN 'above'
            WHEN AVG(p.monthly_pay) < c.company_avg THEN 'below'
            ELSE 'same' END AS verdict
FROM ferry_pay_slips p
JOIN (SELECT pay_month, AVG(monthly_pay) AS company_avg
      FROM ferry_pay_slips
      GROUP BY pay_month) c
  ON c.pay_month = p.pay_month
GROUP BY p.pay_month, p.crew_group, c.company_avg
ORDER BY p.pay_month, p.crew_group;
```

### In the interview

Say first which slips go into each average: the crew's own slips for one, every slip of the month for the other. Then ask whether the company average counts slips or crews. That one question settles step 2.

Test four small cases by hand. Try crews of different sizes, a crew that equals the company average, and a crew paid in only one month. Then try a month with a single crew, which is always the same as the company. No column here can be NULL. If `monthly_pay` could be, `AVG` would skip those slips. A crew with only NULL pay would then have a NULL average, fall through to `ELSE` and wrongly read same.

Compare the exact averages. Rounding first could turn a small gap into a tie. Some databases also cut the average of whole numbers to a whole number, so there you would turn the pay into a decimal first.

The query reads the slips twice: once for the months and once for the crews. Both reads grow with the number of slips. The averages table has one row a month, so the join is cheap. An index on `(pay_month, crew_group, monthly_pay)` holds every column the query needs, already in group order. The database can then read the index alone and skip most of the sorting.

At mid level, get the company average from the slips of the right month, and give a tie its own branch. At senior level, also explain why averaging the crew averages differs, and what the query reads on ten years of slips.

### Check yourself

1. In step 1, why does one average for the whole table make the engine crew read below in March?
2. In step 2, when do the average of the slips and the average of the crew averages agree?
3. In step 3, why does the join neither lose a slip nor repeat one?
4. In step 4, why does adding `c.company_avg` to the `GROUP BY` not change the groups?
5. In step 5, which rows reach the `ELSE`, and what would they read with only two branches?

## Company average inside the comparison

We can also skip the join. Work out each crew's average first, then compute the company average inside the `CASE`, from the slips of the same month.

```sql
SELECT g.pay_month AS pay_month,
       g.crew_group AS crew_group,
       CASE WHEN g.crew_avg > (SELECT AVG(s.monthly_pay) FROM ferry_pay_slips s
                               WHERE s.pay_month = g.pay_month) THEN 'above'
            WHEN g.crew_avg < (SELECT AVG(s.monthly_pay) FROM ferry_pay_slips s
                               WHERE s.pay_month = g.pay_month) THEN 'below'
            ELSE 'same' END AS verdict
FROM (SELECT pay_month, crew_group, AVG(monthly_pay) AS crew_avg
      FROM ferry_pay_slips
      GROUP BY pay_month, crew_group) g
ORDER BY g.pay_month, g.crew_group;
```

The inner query uses a value from the outer row, `g.pay_month`, so it is a correlated subquery: it runs again for each row. Leave out that `WHERE` and every month is compared with the whole table, the mistake of step 1.

It gives the same rows, but it can average a month's slips up to twice for every crew in that month. It reads well on a small table, or when you want only one month. With many crews a month, the join is better, since it works out each month once.
