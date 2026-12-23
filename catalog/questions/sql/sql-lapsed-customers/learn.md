## Pattern

Finding the members of one group who are missing from another, such as customers who stopped coming back. The running example has four customers. Ana bought in both halves, Ben twice in the first half, and Cleo only in the second. Dev bought in the first half and again in 2027.

## Key insight

"Never bought in the second half" is about a customer, not about one sale. A test on a single row can't see the customer's other rows. So make a list of names for each half, and take the second list away from the first. Each name comes out once, however many sales it had.

## Questions that lead there

1. Look at the sales and the half each falls in (picture: bakery). Who bought in the first half and never in the second? What about Dev's sale in 2027?
2. Suppose one `WHERE` asks for "first half and not second half" (picture: row-by-row). Which of Ana's sales passes, and is Ana in the result?
3. Which names bought in the first half, and which in the second (picture: two-lists)? Which list is a sale on 30 June on, and one on 1 July?
4. Take the second list away from the first (picture: take-away). Who goes, who stays, and how many times should Ben appear?
5. Swap the two lists (picture: which-first). Who comes back now, and is that a lapsed customer?
6. Would it be enough to check each customer's latest sale (picture: latest-sale)? What happens to Dev?
7. Now take one first-half sale at a time and ask whether that buyer has a second-half sale (picture: ask-each). Which rows stay, and why is Ben there twice?

## Traps

- **Keeping customers who bought in both halves.** They filter to the first half and stop, or test both halves on one sale. Ask: "Is the customer with a sale in each half still in your result?" Let them run `both-halves`.
- **Repeating customers who bought often.** They keep one row for each first-half sale. Ask: "How many rows does a customer with three first-half sales give?" Let them run `many-in-first`.
- **Swapping the halves.** They take the first half away from the second. Ask: "Is a customer who bought only in August lapsed, or new?" Let them run `only-second-half`.
- **Trusting the latest sale.** They keep a customer whose latest sale is in the first half. Ask: "What if the latest sale is in 2027?" Let them run `repeat-and-next-year`.

## Prerequisites

- Filtering rows by a range of dates with `BETWEEN`, which includes both ends.
- Reading a table where one customer has several rows.
- Knowing that `WHERE` tests one row at a time.
