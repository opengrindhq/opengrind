## Pattern

Greedy cuts from the left: work out the sum each part must have, then close a part the first time it gets there.

## Key insight

Each part must be a third of the total. Cutting at the first place that gives that sum is safe, because the numbers between it and any later place add up to 0. After two cuts, what is left is a third by itself.

## Questions that lead there

1. Show `question`. How would you check every way to place two cuts, and how many ways are there for 50,000 numbers?
2. If three equal parts cover the whole array, what does each part add up to?
3. What if the total doesn't divide by 3?
4. You know the sum part 1 needs. Where could the first cut go? Show `cut-walk`, then step through the first cut.
5. What should the sum be at the start of part 2? Step to the second cut.
6. Do you need to add up part 3? What do you still have to check about it? Step to the end.
7. The sum can reach the target again later. Could the later place be better? Show `early-or-late`, one stage at a time.
8. What do the numbers between the two places add up to?
9. What does it mean if the walk makes only one cut? Show `one-cut`, then step through it.
10. When every number is 0, the walk makes more than two cuts. Is the answer still true?

## Traps

- **Any order.** Looking for a third and two thirds without checking which comes first. Ask: "Which place has to come first?" Let them run `trap-any-order`.
- **Two hits.** Counting places where the sum from the very start is a third, without starting again. Ask: "What should that sum be at the second cut?" Let them run `trap-two-hits`.
- **A cut after the last number.** Ask: "If you cut there, what is left for part 3?" Let them run `trap-last-cut`.
- **No check that the total divides by 3.** Rounding the target can make a wrong sum look right. Let them run `total-not-divisible`.

## Prerequisites

- Keeping a running sum over an array.
- The remainder of a division, to test whether a total divides by 3.
