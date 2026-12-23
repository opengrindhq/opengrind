## Pattern

One row for each group, with a count of the different values and a sorted list of them in one cell: remove the repeats first, then group, count and join.

## Key insight

The count and the list must both see each product once a day. Keep each day and product pair once before grouping, and both columns read the same clean rows. The names have to be sorted as they are joined, because a table promises no order for its rows.

## Questions that lead there

1. Take 3 July. How many sales are there, how many different products, and what should its list say? (picture: by-hand)
2. We group the sales by day, count the rows and join the names. Which counts come out wrong, and why is the count for 1 July right? (picture: every-sale)
3. Suppose the count skips repeats. What does the list for 3 July say now, and why did it not change? (picture: inside)
4. If the list skips repeats too, what is still different from the text we want? (picture: inside)
5. What if the repeats were gone before we grouped? Which two columns decide that a sale is a repeat? (picture: once-a-day)
6. Eggs sold on all three days. Should any of those rows go? (picture: once-a-day)
7. Now each group holds each product once. In what order do the names get joined, and who decided it? (picture: as-they-come)
8. Where would you ask for A to Z: at the end of the query, or inside the join? (picture: name-order)
9. Are Pears and pears one product or two, and which comes first in the list? (picture: capitals)

## Traps

- **Counting every sale.** The count and the list both see the repeats. Ask: "How many names does your list show for 1 May, and how many products sold?" Let them run `repeated-product-day`.
- **Fixing the count alone.** The count skips the repeats, but the list is built from every sale. Ask: "Does the number of names in your list match your count?" Let them run `repeated-product-day`.
- **Trusting the stored order.** The names are joined in the order the rows come out. Ask: "Does the table promise any order for its rows?" Let them run `out-of-order-inserts`.

## Prerequisites

- Grouping rows with GROUP BY and counting them.
- Removing repeated rows with DISTINCT.
- Joining the text values of a group into one cell.
- Sorting text in alphabetical order.
