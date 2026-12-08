## Pattern

A best sum over runs whose length lies in a range. Totals come from running totals, and a sliding minimum over the allowed starts keeps each step to constant work.

## Key insight

A run's total is the difference of two running totals. For each end day, the allowed starts form a block that slides right as the end day moves. Only the smallest running total in that block matters, and a deque of starts keeps that minimum at its front.

## Questions that lead there

1. For one end day, which start days are allowed?
2. As the end day moves right, what happens to the block of allowed starts?
3. If two candidate starts are both in the block, when can the older one be dropped?
4. When does a start fall out of the block for good?
5. Which start is always the answer at the front?

## Traps

- **Ignoring the lower limit.** Ask: is a single good day allowed when the shortest run must be two days? Let them run `lower-bound-trap`.
- **Ignoring the upper limit.** Ask what a run of three good days does when the limit is two. Let them run `upper-bound-trap`.
- **Starting the best at zero.** Ask whether an empty run is allowed. Let them run `all-negative-exact`.

## Prerequisites

- Running totals, and how a range total is a difference of two of them.
- Keeping a deque of candidates and dropping items from both ends.
