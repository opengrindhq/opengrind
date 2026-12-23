A club keeps one row for each member and year, with the money that member brought in. We want the members who brought in more than zero in 2025.

<figure data-figure="wanted"></figure>

The hard part is small but easy to miss. The year and the amount must both be right on the same row, and "positive" leaves out zero as well as refunds.

## Filter to 2025 and positive revenue

There is one table, so the whole answer is in the `WHERE` clause. It looks at one row at a time and keeps the row only when its test is true. We try each test alone first, to see what it lets through.

### Test the amount alone

"Positive revenue" suggests one test: is `revenue` above zero?

<figure data-figure="amount-alone"></figure>

A good year in the past or the future says nothing about 2025. The query must read the year too.

### Keep only the 2025 rows

So we test `spend_year` instead.

<figure data-figure="year-alone"></figure>

The table allows one row for each pair of member and year. That is why one year holds each member at most once, and the query needs no `DISTINCT`.

### Choose the right amount test

Two members are left who should not be: one with a refund bigger than their sales, and one with exactly zero. Here are three amount tests on the same rows.

<figure data-figure="which-sign"></figure>

The question says strictly greater than zero, so the last one is right. There is no smallest amount: a tenth of a penny counts.

### Ask both on the same row

Now we join the two tests with `AND` and run them on the whole table.

<figure data-figure="same-row"></figure>

Without `ORDER BY`, a database may return the rows in any order. The question asks for the smallest id first, so we write it.

Here is the whole query.

```sql
SELECT member_id
FROM club_yearly_spend
WHERE spend_year = 2025
  AND revenue > 0
ORDER BY member_id;
```

### In the interview

Say first what one row holds: one member in one year. Then ask whether zero counts as positive, and whether revenue can be negative. Those two answers choose the comparison.

Test it on small tables. Try a member with exactly zero in 2025, one with a refund, and one who earned only in another year. Then try a table where nobody qualifies: no rows come back. No column can be `NULL` here. If `revenue` could be, `NULL > 0` is not true, so the row would be left out.

The query reads every row of the table once. The primary key starts with `member_id`, so it can't lead straight to one year. An index is a sorted copy of some columns, and one on `(spend_year, member_id, revenue)` puts the 2025 rows side by side. They are already in `member_id` order there, so the sort goes too.

At mid level, get the year, the zero and the refund right, and say why no `DISTINCT` is needed. At senior level, also give that index, and say why the year comes first in it.

### Check yourself

1. Why do members 1 and 3 come back when only the amount is tested?
2. Why can no member appear twice once the year is fixed?
3. Which member does "not zero" let in, and which does "zero or more" let in?
4. Member 3 passes the year test on one row and the amount test on another. Why is member 3 still left out?
5. What could change in the result if we left out `ORDER BY`?

## Pick the 2025 rows in a CTE first

A CTE is a named query, written with `WITH`, that the main query reads like a table. Here it holds the 2025 rows, and the main query tests the amount.

```sql
WITH target AS (
  SELECT member_id, revenue
  FROM club_yearly_spend
  WHERE spend_year = 2025
)
SELECT member_id
FROM target
WHERE revenue > 0
ORDER BY member_id;
```

It returns the same members, because each row still has to pass both tests. For two short tests it is only longer. It is the better choice when later steps use the 2025 rows more than once, such as comparing each member with the year's average. The year is then written in one place.
