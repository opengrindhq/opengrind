## Pattern

Measuring a share, where the same pair can appear many times in each table and the count must treat each pair once.

## Key insight

The unit you count is the pair, not the row. Reduce each table to its set of pairs first, then compare the two counts. An empty set of requests needs its own answer, because dividing by zero does not give a rate.

## Questions that lead there

1. In the example, list every pair that was asked. How many are there?
2. Which of those pairs were accepted? Check each one against the acceptances table.
3. Suppose the same pair is in the requests three times. How many requested pairs does that make: one or three?
4. What is the rate on the example before rounding? Does your query get the same number?
5. If a pair is accepted twice, does your numerator go up by one or by two?
6. What should happen to an acceptance for a pair that nobody asked? Should it appear in the count?
7. If nobody asked anyone at all, what should the answer be? What does your division do?

## Traps

- **Counting rows, not pairs.** The count grows with the rows, not the pairs. Ask how many rows the pair 10 to 20 takes up in the requests. Let them run `duplicate-requests`.
- **Counting acceptances as they come.** A pair accepted twice adds two to the top. Ask how many accepted pairs that is. Let them run `duplicate-acceptances`.
- **Ignoring the empty case.** The division has no answer when the bottom is zero. Ask what your query returns when there are no requests at all. Let them run `no-requests`.
- **Counting acceptances for pairs nobody asked.** Ask who asked rider 99 to be their buddy. Let them run `orphan-acceptance`.

## Prerequisites

- Counting rows with COUNT and grouping them.
- Matching two lists of pairs on both columns at once.
- Dividing one count by another, and what happens when the divisor is zero.
