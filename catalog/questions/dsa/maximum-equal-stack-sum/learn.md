## Pattern

Greedy: compare the three sums, and remove the one item that can't be part of any answer.

## Key insight

Removing items never raises a sum, so no shared sum can be above the smallest of the three. While the sums differ, the stack with the largest sum must lose its top item.

## Questions that lead there

1. Show `question`. Which sums can stack 1 stop at, if items leave only from the top?
2. How would you find the best shared sum with no cleverness at all? Show `rebuild`, then step through it.
3. What does each try do again from the start? How much work is that for 100,000 items in each stack?
4. Go back to the three full sums: 10, 10 and 11. Could all three end at 11? Why not?
5. So what is the highest sum still possible, at any moment? Show `bring-down` at its start: every column above it is crossed out.
6. Which stack has to lose an item, whatever the answer is? Step through `bring-down`.
7. When are more columns crossed out, and when do they stay the same?
8. When the sums become equal, how do you know you didn't skip a larger match?
9. What happens when the stacks share no sum above 0?

## Traps

- **Removing the largest top item.** Ask: "Does a big item on top mean its stack's sum is too big?" Let them run `largest-top-trap`.
- **Lowering every stack to the first smallest sum, just once.** A stack can jump below it, and then the smallest sum is lower. Let them run `two-match-third-differs`.
- **Stopping when two of the sums match.** All three must be equal. Let them run `two-match-third-differs`.
- **Adding up a stack again after each removal.** The answer is right but the time is O(n²). Subtract the removed item instead. Let them run `random-max`.

## Prerequisites

- Adding up a list, and keeping the sum current by subtracting one item.
- What the top of a stack is.
- Saying why a greedy step is safe, at least informally.
