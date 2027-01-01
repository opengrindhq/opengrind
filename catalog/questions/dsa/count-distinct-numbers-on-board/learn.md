## Pattern

Simulate a small case, spot what every step has in common, then replace the simulation with a count.

## Key insight

Dividing `x` by `x - 1` leaves 1 for every `x` of 3 or more. So each number writes the one just below it, and the chain from `n` goes all the way down to 2.

## Questions that lead there

1. Show `question`. The board holds 4. Which `i` from 1 to 4 leaves remainder 1?
2. 3 is on the board now too. What does 3 write on the next day?
3. How would you work this out for any `n`, with no cleverness at all? Does a number need checking twice? Show `check-all`, then step through it.
4. Look at the first few steps. Which new number turns up every time, next to `x`?
5. Why does `x` divided by `x - 1` always leave 1? Try 9 and 8, then 3 and 2.
6. So how many of the numbers `x` writes do we need to follow? Show `chain`, then step through it.
7. Why does the chain stop at 2? What is any number `% 1`?
8. Where does the chain start, where does it end, and how many numbers is that?
9. What is on the board when `n` is 1?

## Traps

- **Forgetting that n can be 1.** Returning n - 1 gives 0, but the 1 written at the start stays on the board. Let them run `one-number`.
- **Counting 1 as well.** Stepping the chain on from 2 to 1 gives n instead of n - 1. Ask: "What is 2 % 1?" Let them run `example-1`.
- **Checking only the first number.** The numbers that n writes can write more. On `example-1`, 4 writes only 3, and it is 3 that writes 2.

## Prerequisites

- The remainder operator, `%`.
- A set, for the simulation.
