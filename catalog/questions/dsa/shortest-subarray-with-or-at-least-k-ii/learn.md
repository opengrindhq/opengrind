## Pattern

A window that grows on the right and shrinks on the left, where removing a number must be easy to undo in the count.

## Key insight

The OR of a window only gains bits as the window grows, and only loses them as it shrinks. So the shortest good run ending at each right end is found by moving the left end forward while the window still reaches `k`. Keeping a count for each bit lets you know which bits still hold after a number leaves.

## Questions that lead there

1. How many runs are there for 200,000 numbers, and how many do you need to look at?
2. If a run reaches `k`, what happens to its OR when you add a number on the right?
3. What happens to the OR when you drop a number from the left?
4. Is a single running OR enough to know the OR after dropping a number? What does it lose?
5. What extra information would tell you exactly which bits are still set?
6. For each right end, which length do you want to record, the longest or the shortest?

## Traps

- **Adding instead of OR-ing.** Ask: "What is one OR one, and what is one plus one?" Let them run `sum-trap`.
- **Keeping bits after they leave.** Ask: "Is the first number still in the window after the left end moves past it?" Let them run `stale-bits-trap`.

## Prerequisites

- Bitwise OR and bit masks.
- Two-pointer windows over an array.
