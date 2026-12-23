A market wants to know which sellers' second sale was of their favorite brand. Here are five sellers, their sales, and the items they sold.

<figure data-figure="tables"></figure>

The hard part is the word "second". It means a place in one seller's own sales, and some sellers have no sale in that place. They still need an answer.

## Number each seller's sales and keep the second

### Give each seller a list

First join `sales` to `items`, so each sale carries its brand.

<figure data-figure="find-brand"></figure>

Next we need each sale's place among the same seller's sales. A window function gives it. It computes a value for each row from a group of related rows, and it keeps every row.

`PARTITION BY seller_id` makes one group for each seller. `ORDER BY sold_on` inside `OVER` puts the earliest sale first.

<figure data-figure="lists"></figure>

### Settle a shared day

`ROW_NUMBER` gives the rows of a list the numbers one, two, three. Two sales on one day still need an order between them. The statement gives the rule: the smaller `sale_id` comes first.

<figure data-figure="same-day"></figure>

So the sort inside `OVER` is `sold_on, sale_id`. Without the second column, the query may be right today and wrong tomorrow, because nothing fixes the order of two equal days.

### Keep number two

`WHERE` can't see the number in the query that makes it. The database applies `WHERE` before it computes window functions. So we number the sales in a `WITH`, a named query that comes first, and filter in the query that reads it.

The query calls the numbered sales `ranked`. It needs only `seller_id`, `brand` and the number, `rn`. The picture also shows the sale and its day, so you can check the order.

<figure data-figure="second"></figure>

### Bring every seller back

Two sellers are missing from `second_sale`, and the result needs a row for each seller. So the last query starts from `sellers`, and the kind of join decides who stays.

<figure data-figure="keep"></figure>

### Compare the brands

Now each seller has one row with two brands in it, and either one can be `NULL`. Comparing with `=` gives `NULL` when either side is `NULL`. `NULL` is not true, so `CASE` goes to `ELSE` and answers no, which is what we want.

<figure data-figure="compare"></figure>

We compare brands, not items. A different item of the favorite brand still counts.

The test must be written this way round. Two others look just as good and break on `NULL`.

<figure data-figure="other-tests"></figure>

Here is the whole query.

```sql
WITH ranked AS (
  SELECT s.seller_id,
         i.brand,
         ROW_NUMBER() OVER (PARTITION BY s.seller_id ORDER BY s.sold_on, s.sale_id) AS rn
  FROM sales s
  JOIN items i ON i.item_id = s.item_id
),
second_sale AS (
  SELECT seller_id, brand FROM ranked WHERE rn = 2
)
SELECT v.seller_id AS seller_id,
       CASE WHEN sc.brand IS NOT NULL AND sc.brand = v.favorite_brand THEN 'yes' ELSE 'no' END AS answer
FROM sellers v
LEFT JOIN second_sale sc ON sc.seller_id = v.seller_id
ORDER BY v.seller_id;
```

`sc.brand IS NOT NULL` only spells out that a missing second sale is a no. The query gives the same rows without it.

### In the interview

Say two things before you write: what decides the second sale when two share a day, and what a seller with no second sale gets. Then name the function and the join.

Test it on small tables:

- a seller whose second and third sales share a day
- a seller with one sale, whose brand is the favorite
- a seller with no sales
- a seller with no favorite, with sales and without
- a seller whose favorite was sold first or third, but not second
- an empty `sellers` table, which gives no rows

The query reads every sale once and sorts the sales by seller, day and id. An index is a sorted copy of some columns. One on `sales (seller_id, sold_on, sale_id)` can remove that sort, though every sale is still read. Each brand is one lookup by the key of `items`.

A mid-level answer settles the shared day and keeps every seller. A senior answer also says why `NULL` ends as no, and what the index saves.

### Check yourself

- Which table holds the brand of a sale, and how do you reach it?
- Two sales share a day. What can go wrong if you sort by `sold_on` only? What if you sort by `sale_id` only?
- Why does the filter on `rn` sit outside the query that computes it?
- Which sellers does a plain `JOIN` lose?
- What does `brand = favorite_brand` give when one side is `NULL`, and where does `CASE` send it?

## Take the second sale with an offset

Instead of numbering every sale, ask for one sale per seller. The query in brackets, a correlated subquery, runs once for each seller. It sorts that seller's sales, skips one, and returns the brand of the next.

<figure data-figure="skip"></figure>

Because the outer query reads `sellers` alone, every seller keeps a row with no join at all.

```sql
SELECT v.seller_id AS seller_id,
       CASE WHEN (
         SELECT i.brand
         FROM sales s
         JOIN items i ON i.item_id = s.item_id
         WHERE s.seller_id = v.seller_id
         ORDER BY s.sold_on, s.sale_id
         LIMIT 1 OFFSET 1
       ) = v.favorite_brand THEN 'yes' ELSE 'no' END AS answer
FROM sellers v
ORDER BY v.seller_id;
```

With an index on `sales (seller_id, sold_on, sale_id)`, each seller costs at most two index entries and a few lookups by key, however many sales they have. So it beats the numbering when sellers have long histories. Without the index, it may read the whole `sales` table again for each seller, and the numbering wins.
