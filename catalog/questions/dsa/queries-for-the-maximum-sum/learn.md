## Pattern

Answer the queries in an order that suits us, highest first threshold first. Pairs then only ever join, and a Fenwick tree over the second values finds the best sum quickly.

## Key insight

A pair that reaches a high first threshold also reaches every lower one. So if the first threshold only falls, no pair ever has to leave. That leaves one question per query: the best sum among second values at or above a threshold.

## Questions that lead there

1. Show `question`. For the query [2, 4], which pairs count, and which of them has the largest sum?
2. How would you answer a query with no cleverness at all? Show `corners`, then step through it. Before each step, ask which dots the corner will hold.
3. How many checks is that for 100,000 queries on 100,000 pairs?
4. All the queries are known at the start. Do we have to answer them in the order they came?
5. A pair reaches a first threshold of 6. What about a first threshold of 2? So which query would you take first?
6. Show `joining`, then step through it. Before each step, ask which pairs join. Does any pair ever leave?
7. Once the first threshold is dealt with, what does the query still ask about the joined pairs?
8. Number the second values from the highest down. Which places does a second threshold of 4 keep?
9. Show `blocks` one stage at a time. Which blocks make up places 1 to 3? Which ones take a new sum at place 1?
10. Show `best-in-blocks`, then step through it. Before each step, ask which blocks turn orange or green. When (2, 1) joins, why does nothing change?
11. The answers came out in a different order. Where does each one go?

## Traps

- **Checking only the first threshold.** Ask whether the pair with the largest sum reaches both. Let them run `ignore-second-trap`: it gives 10, not 9.
- **Using "more than" for "at least".** Ask whether a pair equal to both thresholds counts. Let them run `limit-single`: it gives -1, not 2000000000.
- **Taking the lowest first threshold first.** Pairs that joined early are then too small for later queries, and nothing removes them. Let them run `none-clear`: the first answer comes out as 9, not -1.
- **Numbering the second values from the lowest up.** The blocks then cover values up to the threshold, not from it. Let them run `best-inside`: the first answer comes out as 2, not 30.
- **Returning the answers in sweep order.** Ask what the caller expects first. Let them run `falling-first`: the -1 comes out first, not last.

## Prerequisites

- Sorting by a key, and sorting positions instead of values.
- Binary search in a sorted list.
- Writing a number as a sum of powers of two.
