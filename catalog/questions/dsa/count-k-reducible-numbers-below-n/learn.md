## Pattern

Digit DP with binomial coefficients: group the numbers below n by their count of 1s, and count each group from the digits of n.

## Key insight

Above 1, the first step turns a number into its count of 1s. So only the count matters, and the numbers below n with each count can be counted without listing them.

## Questions that lead there

1. Show `question`. What does one step do to 6? And to 7?
2. How would you get the answer with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers is that when `s` has 800 digits?
4. Look at one row of that picture. What did its numbers have in common, and how did they end?
5. After the first step, how many steps are left? Which counts of 1s can still finish? Show `steps-left`, then step through it.
6. Take three free places, each 0 or 1. How many ways have exactly one 1? Show `ways`, then step through it.
7. Write a number smaller than `1010`. Where does it first differ from `1010`, and what does it hold there?
8. After that place, which digits are free? Show `below-n`, then step through it.
9. In the second block, why do the numbers land one row lower down than the free digits alone say?
10. Now you know the size of each row and which rows finish. Show `add-up`, then step through it.

## Traps

- **Counting n itself.** Ask: "Is n below n?" The walk never adds it, so no extra line is needed at the end. Let them run `n-is-reducible`.
- **Comparing with k instead of k - 1.** The first step is already spent on reaching the count. Let them run `all-ones-seven`.
- **Charging the count 1 a step.** It needs none, and the boxes above it are built on that. Let them run `two-digits`.
- **Forgetting the 1s already copied.** The free places hold only part of the count. Let them run `all-ones-two`.
- **Keeping the row with no 1s.** It holds only the number 0, which isn't positive. Let them run `one-digit`.
- **No remainder while adding.** The counts have hundreds of digits. Let them run `long-lead`.

## Prerequisites

- Reading and writing small numbers in binary.
- Filling a list or a grid from earlier entries.
- Adding under a modulus.
