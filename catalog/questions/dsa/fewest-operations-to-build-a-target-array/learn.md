## Pattern

Undo the operations from the target, then count the ones in each number's binary digits.

## Key insight

Every 1 digit in binary is one add to one entry. The doublings are shared by the whole array, so the longest number alone sets how many there are.

## Questions that lead there

1. Show `question`. Try to build it by hand. How do you decide when to double?
2. What does a doubling leave behind: odd entries, even ones, or both?
3. So if an entry of the target is odd, what must have happened to it after the last doubling?
4. When every entry is even, what can we undo? Show `undo`, then step through it.
5. Could it be cheaper to take ones off an even array instead of halving it? Try a single 6, then a single 2.
6. Each pass asks whether a number is odd, then halves it. What is that reading? Show `digits`, then step through it.
7. Which part of a number in binary gives its adds?
8. Two numbers have different lengths. Does each one pay for its own doublings? Show `count`, then step through it.
9. What should the answer be for an array of zeros?

## Traps

- **Charging doublings to each entry.** Ask: "When you double, which entries change?" Let them run `shared-doublings`.
- **One doubling too many.** A number with 3 digits needs 2 doublings, since its first add comes before any. Let them run `example-2`.
- **Minus one for zeros.** If the code takes 1 from the longest length every time, let them run `single-zero`.
- **Halving only some entries.** If they halve each number on its own, ask what the operation really does to the others.

## Prerequisites

- Arrays and a single pass over them.
- Writing a small number in binary, and why halving drops its last digit.
