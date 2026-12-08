## Pattern

One pass from left to right, keeping two numbers: the best run that ends at the current value, and the best total seen so far.

## Key insight

A run that ends at the current value either starts fresh here or extends the best run that ended at the value before. If that best run has a negative total, it can only lower any later run, so starting fresh is always at least as good. Two running values are enough, so the work per value is constant.

## Questions that lead there

1. Write the brute force out loud. How many runs is that for 100,000 numbers?
2. For one number, which runs end exactly there?
3. If the best run ending at the previous number is negative, does it help the number you are on?
4. So how does the best run ending here relate to the best run ending before it?
5. Where do you keep the best total you have seen so far?

## Traps

- **Throwing the total away when it goes negative, starting from empty.** Ask: "What is the best answer when every number is negative?" Let them run `all-negative`.
- **Only the whole list or one number.** Ask whether a run in the middle can win. Let them run `best-middle`.
- **Taking the whole list when a dip sits inside it.** Ask whether the part after the dip can beat the whole list. Let them run `dip-then-rise`.

## Prerequisites

- Arrays and a single pass over them.
- Sums of consecutive values, and why a negative sum hurts a later run.
