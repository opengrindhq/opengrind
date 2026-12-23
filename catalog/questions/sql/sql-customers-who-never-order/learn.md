## Pattern

Keeping the rows of one table that have no matching row in another. The running example is a bike-share scheme with four riders. Bo has two rentals, and Ada, Cy and Di have none. One more rental has no rider recorded, and one names rider 9, who is not in `riders`.

## Key insight

Go through the riders one at a time and look for a rental with that rider's id. Keep the rider when nothing is found. A rental with a NULL `rider_id` equals nobody's id, so it is never found and hides no one. Asking instead whether an id is missing from a list lets that one NULL empty the whole answer.

## Questions that lead there

1. Look at the two tables. Which riders have never taken out a rental, and which rentals belong to none of our riders? (picture: meet)
2. Collect every `rider_id` from the rentals in a list, and keep the riders who are not in it. How many rows come back? (picture: list-check)
3. Compare Ada's id with each id in the list. What does the comparison with NULL give, and why? (picture: list-check)
4. Now look for one rental with Bo's id, then for one with Ada's. What does each search find? (picture: one-rider)
5. Does the rental with no rider count as a match for Ada? (picture: one-rider)
6. The search finds rentals for Bo and nothing for Ada, Cy and Di. Who stays? (picture: decide)
7. Two riders are both called Noa and neither has a rental. How many rows should come back? (picture: same-name)
8. If you attach the rentals to every rider and keep riders with none, what does Ada's row look like? How can you pick it out? (picture: empty-side)
9. Count the joined rows for each rider. What count does Ada get, and why is it not zero? (picture: count-rows)

## Traps

- **A NULL in the list of ids.** The query compares each id with a list that holds a NULL, and returns nothing. Ask: "Is Bo's id different from an id we don't know?" Let them run `null-rider-rental`.
- **Counting the joined rows.** The query groups the joined rows and keeps a count of zero, but the empty row counts as one. Ask: "How many joined rows does a rider with no rentals have?" Let them run `no-rentals`.
- **Removing repeated names.** The query adds `DISTINCT`, so two riders with one name become one row. Ask: "How many riders called Noa should come back?" Let them run `same-name-no-rentals`.

## Prerequisites

- Matching rows of two tables on a shared id, and what a join does with a row that has no match.
- Filtering rows with `WHERE`.
- A subquery: a query inside another query.
- NULL: a comparison with NULL gives NULL, and `WHERE` keeps a row only when its test is true.
- Grouping rows and counting them, for the last picture only.
