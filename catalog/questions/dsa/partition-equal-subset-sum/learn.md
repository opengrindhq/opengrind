## Pattern

Subset sum, a form of 0/1 knapsack: dynamic programming over the sums a group can reach, with each number used at most once.

## Key insight

Each group must make half the total. Once the same numbers are decided, what comes next depends only on a group's sum, not on its numbers, so one mark for each sum covers every group that makes it.

## Questions that lead there

1. Show `question`. If a split exists, how big is each group's total? Can you know that before looking at any group?
2. What if the whole total is odd?
3. If one group makes half, what do the numbers left out make?
4. How would you try every group? Show `splits`, then step through it to the first orange circle.
5. Why can we stop when the sum goes past half?
6. Step on to the second orange circle. What is the same about the two, and what is different?
7. So what do we need to remember about a group? Show `sums` at its start.
8. A new number can stay out or go in. What does each choice do to the marks in the row above? Step through `sums`.
9. Each row reads only the one above. Could a single row do? Which sums should we visit first? Let them guess, then step through `up`, then `down`.
10. How many sums can there be for 200 numbers of at most 100?

## Traps

- **Visiting the sums from small to large.** Ask which number marked the sum they just read. Step through the picture that goes up, then let them run `number-reuse`.
- **Filling the lighter group, biggest number first.** Ask whether the two biggest numbers must be apart. Let them run `greedy-trap`.
- **Checking only that the total is even.** Ask whether an even total promises a split. Let them run `even-no-split`.
- **Missing a number that is exactly the target.** Ask whether one number can be a whole group. Let them run `equal-pair`.

## Prerequisites

- Lists and nested loops.
- Recursion that tries two choices, enough to read a small tree of calls.
- Sums, and what makes a total even or odd.
