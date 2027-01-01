## Pattern

Count by independent choices: where the changes go, then which values fill them in.

## Key insight

Every way of placing the changes gives the same number of sequences. So the answer is the number of ways to place them, times `values × (values - 1)^changes`.

## Questions that lead there

1. Show `question`. Which elements count as a change, and can the first one be a change?
2. Build a sequence one element at a time. What can the next element do, and how many choices does each option have?
3. Do those numbers depend on what the last value was? So what do we need to remember at each position?
4. Show `by-position`, then step through it. Which two cells feed each new cell, and why is one multiplied by 2?
5. How many cells is that for 100,000 positions and 50,000 changes?
6. Say someone tells you which positions change. How many sequences fit? Show `one-choice`, one part at a time.
7. Move the changes somewhere else. Does that number change?
8. So what is left to count? Show `places`, then step through it. Why divide by 2 at the end?
9. We only keep remainders. How do we divide one by another?

## Traps

- **Letting the first element be a change.** Ask: "What would it differ from?" Let them run `pair-trap`.
- **Giving each change all of the values.** A change must differ from the element before it, so one value is out. Let them run `alternating`.
- **Dividing remainders with ordinary division.** Ask whether the remainder of a quotient is the quotient of the remainders. Let them run `half-changes`.

## Prerequisites

- Counting ways to pick items when order doesn't matter.
- Remainders, and raising a number to a power by repeated squaring.
- Modular inverse: with a prime modulus, dividing by a number is multiplying by its power `MOD - 2`.
