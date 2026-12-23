## Pattern

Finding the ids that are in exactly one of two tables, when either table can be missing some. The running example is a bike-share with three profiles and three balance rows. Bo and Cy are in both tables, and Cy's amount is NULL. Di has only a profile. Rider 1 has only a balance row.

## Key insight

A query that starts from one table can never return a rider who is not in it. So ask twice: which profiles have no balance row, and which balance rows have no profile? A rider in both tables fails both tests. That also means the two lists never share a rider, so one can go straight under the other. The test is whether the row exists, not whether its amount is filled in.

## Questions that lead there

1. Look at the two tables (picture: two-tables). Which riders are in exactly one of them? Cy's amount is NULL: does Cy have a balance row?
2. Pair the rows where `rider_id` is equal and keep only the pairs (picture: plain-join). Who comes back, and who did we want?
3. Take each profile and look for its balance row (picture: first-direction). Which profile finds none? Which rider did this query never look at?
4. How would you find that rider? Which table do you start from now (picture: second-direction)?
5. Can one rider be on both lists? What happens to the order when one list goes under the other (picture: stack-and-sort)?
6. Now attach the balance rows to every profile and keep the unmatched profiles too (picture: blank-amount). Two amounts are NULL. How do you tell a missing row from a missing amount?
7. Do the same from the balance rows (picture: both-left-joins). Does it give the same answer as before?

## Traps

- **Keeping the pairs.** They join the tables and return the riders who match. Ask: "Both tables hold the same riders. How many rows should come back?" Let them run `identical-tables`.
- **Checking one direction.** They find the profiles with no balance row and stop. Ask: "Where would your query find a rider who has no profile?" Let them run `only-balances`.
- **Testing the amount, not the row.** They treat a NULL amount as a missing balance row. Ask: "Does this rider have a row in rider_balances?" Let them run `null-balance`.
- **Forgetting the sort.** They stack the lists and trust the order they come in. Ask: "The first list ends with a larger id than the second begins with. What comes out?" Let them run `one-each-way`.

## Prerequisites

- Matching rows of two tables on a shared id.
- A query inside another query, run for one row at a time.
- Telling a missing row from a row that holds NULL.
- Sorting a result by one column.
