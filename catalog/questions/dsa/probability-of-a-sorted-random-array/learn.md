## Pattern

Counting with stars and bars, then dividing with remainders.

## Key insight

A sorted array is fixed by how many copies of each value it has. So it is a row of N stars and M - 1 bars, and we can count those rows one star at a time.

## Questions that lead there

1. Show `question`. All four arrays are equally likely. What two counts give the chance?
2. For N = 1000 and M = 1000, could you list every array?
3. An array has two 0s and one 2, and it is sorted. How many ways can you write it? Show `copies` up to the copies of each value.
4. How could you draw those copies as one row of marks? Now show the stars and bars.
5. You have every row with one star and two bars. Where can a second star go? Show `add-star` up to the new star.
6. Look for two cells that are the same row. How many times is each row made, and why? Step on to the end.
7. So what do you multiply by, and divide by, for star `i`? Show `walk`, then step through it.
8. The counts get huge, so we keep remainders. If 3 times a number leaves 6 after taking away 7s, how do you get the number back? Show `inverse`, then step through it up to the check with 30.
9. How do you find that number when the prime is 10^9 + 7? Show the last step.

## Traps

- **Counting only arrays with no repeats.** That is C(M, N). Ask: "Is [0, 0] sorted?" Let them run `two-by-two`.
- **Swapping N and M in the formula.** Choosing M spots, not N, gives the right answer when N = M, so it hides. Let them run `three-binary`.
- **Dividing remainders with plain division.** The count is right while it stays under the prime, and wrong after. Let them run `big-both`.
- **A factorial table that stops at 1000.** Ask how large N + M - 1 can get. Let them run `big-both`.

## Prerequisites

- Remainders, and that they can be taken after every multiplication.
- Raising a number to a large power by squaring.
- What C(n, k) counts.
