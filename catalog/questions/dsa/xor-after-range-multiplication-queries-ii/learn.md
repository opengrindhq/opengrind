## Pattern

Square root decomposition: split the queries by step size, and handle each side the cheap way. Small steps share a difference array of products; big steps are applied directly.

## Key insight

A big step lands on few values, and there are only a few small steps. So big steps can be run one by one, and each small step needs just one pass for all of its queries.

## Questions that lead there

1. Show `question`. Which values does each query multiply?
2. What is the plainest way to run the queries? Show `every-write`, then step through it.
3. Which queries wrote the most, and what do they have in common?
4. For a list of 10,000 values, how many writes does one query with step 1 need? And one with step 1,000?
5. Does it matter which query runs first?
6. Take only the queries with step 2. Starting at index 1, which indices can they ever reach?
7. Along those indices, where does a query's factor begin, and where should it stop? Show `two-writes`, then step through it.
8. The values are remainders, so we can't divide. What number would undo a multiplication by 3?
9. If you know the factor one jump back, what is the factor here? Show `carry`, then step through it.
10. What if every query has a different step? How many passes is that?
11. Which queries should get a shared pass, and which should run at once? Show `two-routes`, then step through it.
12. Where would you put the limit between them? Show `balance`.

## Traps

- **Stopping before the right end.** Ask: "Can the query land on its last index exactly?" Let them run `single-hit-trap`.
- **Undoing right after the right end.** Ask: "Which index would this query have reached next?" The next index in the list can be on another chain. Let them run `stops-mid-chain`.
- **Leaving out the remainder between two multiplications.** Two factors of about 100,000 on a value near a billion no longer fit in 64 bits. In a language with fixed-size integers, let them run `product-overflow`.
- **Giving every step its own pass.** Ask how many different steps 10,000 queries can have, and what one pass costs.

## Prerequisites

- Range updates with a difference array and a running total.
- Remainders, and why a product can be reduced after each multiplication.
- Raising a number to a large power by repeated squaring.
