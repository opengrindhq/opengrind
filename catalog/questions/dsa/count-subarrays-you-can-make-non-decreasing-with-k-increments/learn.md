## Pattern

A sliding window with a cost that can be read at once: running highs added up, minus prefix sums.

## Key insight

Each value must reach the highest value before it. That cost never falls as a subarray grows, so the left end only moves right. The running highs follow next larger values, so their sum can be worked out ahead.

## Questions that lead there

1. Show `question`. To fix `[6, 4, 3]`, what must the 4 become? And the 3?
2. So what does each value in a subarray have to reach?
3. How would you count with no cleverness? Show `every-start`, then step through it.
4. Why may a walk stop at the first subarray over the budget?
5. When does stopping early not help? How many steps is that for 100,000 values?
6. If `[3, 1, 5]` fits the budget, what do you know about `[1, 5]` without pricing it?
7. If start 0 fails at position 2, can it work again at position 3? So which way do the two ends move?
8. The window moves, and we need its cost without walking it. What two sums make up the cost?
9. From position `i`, how long does `nums[i]` stay the highest? What happens after that? Show `highs`, then step through it.
10. A window stops before the end of the list. What are the heights from its highest value on?
11. Which positions can still become the window's highest? Which never can, once a larger value arrives?
12. Show `window`, then step through it. Ask what each green cell and each red cell settles.

## Traps

- **Adding only the drops between neighbours.** Ask: "You raised the 1 to 5. What must the 3 reach now?" Let them run `chained-raise`.
- **Dropping a subarray whose cost equals the budget.** "At most" means equal is fine. Let them run `exact-budget`.
- **Taking the window's first value as its highest.** Ask what happens when a larger value comes in later. Let them run `example-2`.
- **Reading the back of the deque for the highest.** The back is the newest value, the front is the highest. Let them run `descending-tail`.
- **Counting one subarray for each right end.** Every start from the left end to the right end counts. Let them run `all-equal-run`.
- **32-bit sums.** In C++ and Java the sums and the answer can pass 2 billion. Let them run `near-equal-large`.

## Prerequisites

- Prefix sums.
- Finding the next larger value with a stack.
- A window whose two ends move right.
- Keeping a window's highest value in a deque.
