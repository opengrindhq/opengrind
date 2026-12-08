## Pattern

Build the answer one day at a time. Each day's best cost depends only on a few earlier days.

## Key insight

The pass that covers a given day starts no more than 29 days earlier. So the cheapest cover up to that day can be found from the cheapest cover up to a few days before it. A table of best costs, one per day, holds every answer needed for that look-back.

## Questions that lead there

1. For a travel day, what are the ways it can be covered?
2. For each of those ways, which earlier day's cost do you need?
3. What do days with no travel add to the choice?
4. Where do you keep the cheapest cost for each day so you can look back to it?
5. What should a look-back give when it reaches before the first day?

## Traps

- **Ignoring the week pass.** Ask: "A full week of travel in a row, what is the cheapest way to cover it?" Let them run `week-trap`.
- **Choosing the best price per day.** Ask: "Does the pass with the best rate on the first day give the cheapest total?" Let them run `rate-greedy-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Working out a total from smaller totals already known.
