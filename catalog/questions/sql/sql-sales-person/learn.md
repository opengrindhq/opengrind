## Pattern

Keeping the rows of one table that have no matching row in another. The running example is a bakery with three bakers: Ada supplied Riverside Cafe and Mill Street Deli, Ben only Mill Street Deli, and Dev has made no runs. One more Riverside run has no baker recorded.

## Key insight

"Never" is about all of a baker's runs together, so no single joined row can prove it. Go through the bakers one at a time and look for a Riverside run with that baker's id. Keep the baker when nothing is found. A baker with no runs then stays without a special rule, and a run with no baker matches nobody.

## Questions that lead there

1. Look at the two tables. Which bakers have never supplied Riverside Cafe? (picture: meet)
2. Join the bakers to their runs and keep the runs to other cafes. Why is Ada in the result, and where did Dev go? (picture: other-cafe)
3. Can one row of the join tell you that a baker never went to Riverside Cafe? What would you have to look at instead? (picture: other-cafe)
4. For one baker, which runs could leave that baker out, and which can you ignore? (picture: compare)
5. One Riverside run has a NULL `baker_id`. What does comparing it with Ben's id give, and does it count against Ben? (picture: compare)
6. The check finds a run for Ada and nothing for Ben and Dev. Who stays, and does Dev need a rule of their own? (picture: decide)
7. Now collect the ids of the Riverside runs in a list and ask whether Ben's id is not in it. What does the NULL in the list do to the answer? (picture: list-check)
8. Two bakers are both called Ben Hart and neither supplied Riverside Cafe. How many rows should come back? (picture: two-bens)
9. If you attach only the Riverside runs to every baker, what does Ben's row look like? Where must the cafe test go? (picture: empty-match)

## Traps

- **Filtering the joined runs.** The query joins and keeps the runs to other cafes. Ask: "Ada went to both cafes. Which of Ada's rows passes your test?" Let them run `sold-and-others`.
- **Losing bakers with no runs.** A plain join gives them no row, so no later test can keep them. Ask: "What does the join give for a baker who has no runs?" Let them run `never-sold`.
- **A NULL in the list of ids.** The query compares each id with a list that holds a NULL, and returns nothing. Ask: "Is Ada's id different from an id we don't know?" Let them run `null-assignment`.
- **Removing repeated names.** The query adds `DISTINCT`, so two bakers with one name become one row. Ask: "How many bakers called Ben Hart should come back?" Let them run `same-name-twice`.
- **The cafe test in the wrong clause.** The query keeps every baker in the join, then tests the cafe in `WHERE`. Ask: "What is in the cafe column for a baker with no run attached?" Let them run `unrecorded-run`.

## Prerequisites

- Matching rows of two tables on a shared id, and what a join does with a row that has no match.
- Filtering rows with `WHERE`.
- A subquery: a query inside another query.
- NULL: a comparison with NULL gives NULL, and `WHERE` keeps a row only when its test is true.
