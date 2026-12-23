A bakery keeps one row for each baker, and each row says who that baker reports to. We want the name of every baker with at least five direct reports.

<figure data-figure="chart"></figure>

The chart makes it easy to see. The table is harder, because Mara's own row says nothing about who reports to Mara. That is written in the other rows, and most of the work is deciding which of them to count.

## Join to the reports, count per manager, keep five or more

### Match each baker to their reports

A report's row holds the id of their lead. So we look for each baker's id in the `reports_to` column of the other rows.

Both sides are in one table, so we join `bakers` to itself. We read it once as `m`, the manager being checked, and once as `r`, the reports.

<figure data-figure="match"></figure>

The condition is `r.reports_to = m.baker_id`. A `NULL` in `reports_to` equals nothing, so Mara's own row is never counted as a report.

### Count the rows and keep five or more

The join gives one row for each report. The question asks about each lead, so we group the rows by lead and count them.

<figure data-figure="count"></figure>

The test on the count goes in `HAVING`, not in `WHERE`. `WHERE` checks single rows before they are grouped, when there is no count yet.

### Get the limit right

"At least five" means five or more. Nobody in the first table has more than five, so a test for exactly five would look right there. Two more tables check both sides of the limit.

<figure data-figure="threshold"></figure>

### Stop after one level

A report's own reports sit below the lead too, so it is tempting to count them. The question asks for direct reports only.

<figure data-figure="one-level"></figure>

One join is one level, so we join once and add nothing more.

### Group by the id, not only the name

Two bakers can have the same name. If we group by the name alone, their reports are added together.

<figure data-figure="same-name"></figure>

The mistake can also let in someone who doesn't qualify. Two bakers called Sam with three reports each would look like one Sam with six. We keep `m.baker_name` in the `GROUP BY` too, because `SELECT` returns it.

Here is the whole query.

```sql
SELECT m.baker_name
FROM bakers m
JOIN bakers r ON r.reports_to = m.baker_id
GROUP BY m.baker_id, m.baker_name
HAVING COUNT(*) >= 5;
```

### In the interview

Say first what a direct report is: a row whose `reports_to` is this baker's id. Then say that the table is joined to itself, and which copy is the lead. Mixing up the two copies is the easiest slip here.

Test it on small tables:

- a baker with exactly five reports, one with four and one with six;
- a baker with few direct reports but many people further down;
- two bakers with the same name;
- a single baker with no lead and no reports, and an empty table, which both return nothing.

The join can read `bakers` once as `r` and find each lead by primary key. So the work grows with the number of bakers, plus the grouping. An index on `reports_to` keeps the rows of one lead next to each other, which helps the join and the count.

A mid-level answer joins the right way round, groups by the id and tests the count in the right place. A senior answer also says why an inner join is safe here, and what the index changes.

### Check yourself

- Which copy of the table does `reports_to` come from in the join condition, and why?
- Why does Mara's own `NULL` never add to a count?
- Why is it safe that Rhys has no row after the join?
- Why can't the test on the count go in `WHERE`?
- What does a test for exactly five do to a baker with six reports?
- What goes wrong when two bakers called Sam are grouped by name?

## Count each baker's reports in a subquery

We can also skip the join and ask one question for each baker: how many rows name you? A subquery in `WHERE` answers it.

<figure data-figure="per-baker"></figure>

```sql
SELECT m.baker_name
FROM bakers m
WHERE (SELECT COUNT(*) FROM bakers r WHERE r.reports_to = m.baker_id) >= 5;
```

There is no grouping, so two bakers with one name can't be mixed up. It is also the easier one to change if the question asks for bakers with fewer than two reports. Those with none are still there, where the inner join has lost them.

The cost is one count for each baker. With an index on `reports_to` each count is a quick lookup. Without one, each count may read the whole table again, so on a large table the join is the safer choice.
