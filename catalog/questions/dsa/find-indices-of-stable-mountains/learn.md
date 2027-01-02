## Pattern

A linear scan where each item is judged by its neighbour: walk once, and look one place back at each step.

## Key insight

Whether a mountain is stable depends on one height only, the one directly in front of it. That height is already in the input, so one comparison settles each mountain.

## Questions that lead there

1. Show `question`. Mountain 1 is the second tallest. Is it stable, and whose height did you check?
2. Which mountain can never be stable, and why?
3. Suppose you first mark every mountain that is above the threshold. Which mountain does each mark tell you about?
4. Show `mark-first`, then step through it. Before each step, ask whether the next mountain is stable.
5. How many times is each mark read? Is the last one read at all?
6. So do you need to store the marks? What could you read instead?
7. Show `look-back`, then step through it. At each step, which column is compared with the line, and which number is settled?
8. Where should the loop start, and what would go wrong one place earlier?
9. If a height is exactly equal to the threshold, what happens to the mountain behind it?

## Traps

- **Checking the mountain's own height.** Ask: "Whose height does the rule talk about?" Let them run `two-mountains-stable`.
- **Collecting the tall mountain instead of the one behind it.** Ask which of the two the rule calls stable. Let them run `two-mountains-stable`.
- **Using at least instead of strictly greater.** Ask what "strictly taller" says about equal heights. Let them run `equal-to-threshold`.
- **Starting the loop at 0.** In Python `height[-1]` is the last mountain, so mountain 0 can be added by mistake. In other languages it reads outside the array. Let them run `two-mountains-none`.

## Prerequisites

- Arrays, positions counted from 0, and a single loop over them.
- Adding items to a list while looping.
