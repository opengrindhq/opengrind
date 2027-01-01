## Pattern

Simplify the condition first, then sort and binary search for the end of the run that passes.

## Key insight

Without the signs, `|x - y|` and `|x + y|` are the gap and the sum of the two sizes. So a pair passes exactly when the larger size is at most twice the smaller. In sorted order, the partners of each size are the ones right after it, up to that limit.

## Questions that lead there

1. Show `question`. Pick two values and test them by hand. Do both conditions hold?
2. How would you count with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 values?
4. Take 2 and 3, then 2 and -3. What are `|x - y|` and `|x + y|` each time? What changed?
5. So what are those two numbers, in terms of the sizes? Show `sizes-only`, then step through it.
6. Which of the two conditions can never fail? Why?
7. Write what is left using only the larger and the smaller size.
8. Does the order of the list matter to that rule? What order would help?
9. Fix one size as the smaller. Where do its partners sit, and where do they stop? Show `reach`, then step through it.
10. How do you find that stopping place without looking at every size?

## Traps

- **A strict limit.** Stopping before a size exactly twice the other loses a valid pair. Let them run `exact-double-bound`.
- **Sorting the values with their signs.** The rule is about sizes, and -3 is bigger in size than 2. Let them run `falling-chain`.
- **Counting the size itself.** The run starts one place after the size itself, so the size is not its own partner. Let them run `zero-pair`.
- **A 32-bit count.** The number of pairs can pass 4 billion. Let them run `zeros-row`.

## Prerequisites

- Absolute value, and adding and subtracting negative numbers.
- Sorting.
- Binary search for the first value above a limit.
