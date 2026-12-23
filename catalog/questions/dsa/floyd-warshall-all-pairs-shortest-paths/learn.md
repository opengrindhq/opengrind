## Pattern

All-pairs shortest paths, built in one table by allowing one more town as a stop at a time. This is Floyd-Warshall, a form of dynamic programming.

## Key insight

Allow stops at the first few towns only, and suppose the table is right for those. When town `k` is allowed too, a trip through it is a way to `k` plus a way on from `k`. Both are already in the table, so each pair needs one sum.

## Questions that lead there

1. Show `question`. What is the shortest trip from town 0 to town 1? Is it the direct road?
2. If no stops were allowed at all, what would the table hold?
3. Now stops at town 0 are allowed, and nowhere else. Which pairs could get shorter, and what would you add up?
4. Show `turns`, then step through the first turn. Which two cells make the new one?
5. Next, town 1 may be a stop too. Do you need to list the trips that stop at both, or does the table already know their parts?
6. Step on to the turn for town 2. How many stops does the new trip from town 0 to town 3 have, and how many sums did it take?
7. On town 2's turn, can its own row or column change? What does that say about updating in place?
8. Why does town 3's turn change nothing?
9. Which of the three loops must be the outermost? Show `too-early`, then step through it.

## Traps

- **The stop in the innermost loop.** Ask: "When you try the pair 0 and 1, do you know the way from 0 to 2 yet?" Let them run `ordering-trap`.
- **Only trips of two roads.** Ask: "How many roads does the trip from one end of the chain to the other use?" Let them run `long-chain-trap`.
- **Leaving -1 in the table.** Ask what 4 + -1 would say about a road that isn't there. Let them run `example-2`.
- **Trusting the diagonal of the input.** Ask how far a town is from itself. Let them run `lone-town`.

## Prerequisites

- Two-dimensional lists, and which index is the row.
- Nested loops, and saying what each loop variable stands for.
- Directed graphs with a length on each edge.
