A bakery keeps one row for each sale. We want the lapsed customers: those who bought in the first half of 2026 and never in the second half.

<figure data-figure="bakery"></figure>

The hard part is the word "never". Whether a customer came back is written on other rows, not on the first-half sale we are looking at.

## First-half buyers, minus second-half buyers

### Why a test on each sale fails

The query most people write first puts both halves in one `WHERE`:

```sql
SELECT DISTINCT buyer
FROM bakery_sales
WHERE sold_on BETWEEN '2026-01-01' AND '2026-06-30'
  AND sold_on NOT BETWEEN '2026-07-01' AND '2026-12-31';
```

Here is what it does to the sales.

<figure data-figure="row-by-row"></figure>

The second condition changes nothing. A date in the first half is never in the second half, so every first-half sale passes it.

### Make a list of names for each half

To test the customer, we first need to know who bought in each half. That takes two short queries on the same table, one for each range of dates.

<figure data-figure="two-lists"></figure>

The dates are text, but year, month and day are written in that order with fixed widths. So comparing them as text also puts them in date order, and `BETWEEN` works.

Each list now holds names only, so we can compare the customers of one half with those of the other.

### Take the second list away from the first

`EXCEPT` goes between two queries. It returns the rows of the first that are not in the second.

<figure data-figure="take-away"></figure>

`EXCEPT` compares whole rows, so each query must select `buyer` and nothing else. With `sold_on` added, Ana's March row would differ from Ana's October row, and Ana would stay.

### Put the first half first

`EXCEPT` is a subtraction, so the order of the two queries matters.

<figure data-figure="which-first"></figure>

### Why the latest sale is not enough

There is a tempting shortcut with no second list: group by customer and look only at the latest sale.

<figure data-figure="latest-sale"></figure>

The two lists don't have this problem. A sale in any other year is on neither list, so it can't change the answer.

### The whole query

```sql
SELECT buyer
FROM bakery_sales
WHERE sold_on BETWEEN '2026-01-01' AND '2026-06-30'
EXCEPT
SELECT buyer
FROM bakery_sales
WHERE sold_on BETWEEN '2026-07-01' AND '2026-12-31';
```

### In the interview

Say first what lapsed means: on the first-half list, and not on the second. Then ask whether the end days count and what to do with other years.

Test it on small tables:

- a customer who bought in both halves;
- a customer with several first-half sales, who must appear once;
- a customer who bought only in the second half;
- sales on 30 June and 1 July;
- a customer who bought again in 2027, and one who bought only in 2025;
- an empty table, which must return nothing.

`buyer` is never NULL here. If it could be, `EXCEPT` would treat two NULLs as the same name.

Without an index, the query scans the table twice, once for each half. An index on `bakery_sales(sold_on, buyer)` lets the database read only the dates of each half, and it holds the names too. The database must then match the two lists and drop repeats, usually by sorting or hashing the names.

A mid-level answer tests the customer, not the sale, and returns each name once. A senior answer also knows that some databases call this operator `MINUS`. It also says why `EXCEPT ALL` would be wrong: it takes away one copy for each match, so a customer with two first-half sales and one second-half sale would stay.

### Check yourself

- Why does Ana stay in the result when `WHERE` tests both halves on each sale?
- Which list is Dev's sale in January 2027 on?
- Why does Ben appear once, although the first list has Ben twice?
- What would the query return if `sold_on` were also selected on both sides?
- Who comes back if the two queries are swapped, and what kind of customer is that?
- Which customer does the latest-sale shortcut lose?

## First-half buyers with no second-half sale

We can also go through the first-half sales one by one. For each, `NOT EXISTS` runs a small query that looks for a second-half sale by the same buyer.

<figure data-figure="ask-each"></figure>

```sql
SELECT DISTINCT h1.buyer
FROM bakery_sales h1
WHERE h1.sold_on BETWEEN '2026-01-01' AND '2026-06-30'
  AND NOT EXISTS (
    SELECT 1
    FROM bakery_sales h2
    WHERE h2.buyer = h1.buyer
      AND h2.sold_on BETWEEN '2026-07-01' AND '2026-12-31'
  );
```

The inner query looks at other rows, which the plain `WHERE` could not do. An index on `bakery_sales(buyer, sold_on)` makes each look-up quick. Without one, the database may read the whole table again for each first-half sale.

Choose this one when the answer needs more columns, such as the date of each first-half sale. `EXCEPT` would compare those columns too. For names alone, `EXCEPT` is shorter and removes the repeats for you.
