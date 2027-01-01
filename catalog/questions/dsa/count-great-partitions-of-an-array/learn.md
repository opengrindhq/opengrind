## Pattern

Count what fails and subtract it from everything. The failing groups have small sums, so a subset-sum count finds them.

## Key insight

A split fails when one of its groups adds up to less than `k`. If the total is at least `2k`, both groups can't be short at once. So count the splits where group one is short, double it, and take that away from all the splits.

## Questions that lead there

1. Show `question`. What must be true of the two sums for a split to count?
2. How would you count the great splits with no cleverness at all? Show `splits`, then step through it.
3. How many rows would 1,000 numbers need?
4. Compare the blue rows with the orange ones. What happens to a blue row when the two groups swap?
5. So which splits do you have to count, and what do you do with that number?
6. Could one split be blue and orange at once? What would that say about the total? Show `overlap`, then step through it.
7. Group one is short. Which sums can it have? Can it hold a number that is `k` or more?
8. Keep a count for each sum below `k`. A new number stays out or goes in. Which counts change? Show `counts`, then step through it.
9. Can you do it with a single row? In which order must a number visit the sums? Show `one-row`, then step through it.
10. Now put it together. How many splits are left? Show `take-away`, then step through it.

## Traps

- **No check on the total.** Ask: "When both groups are short, how many times did you take that split away?" Let them run `total-below-two-k`: the answer should be 0.
- **Turning away a total of exactly `2k`.** With `total <= 2 * k` the code returns 0. Ask: "Can both groups have exactly `k`?" Let them run `twelve-ones`.
- **Visiting the sums from small to large.** A number then reads a count it has just changed, and is used twice. Let them run `example-4`: it returns 2 instead of 6.
- **Taking away only one kind of failure.** Ask: "What about the splits where group two is short?" Let them run `example-1`: it returns 6 instead of 4.
- **Forgetting the empty group.** It is a short group too. Let them run `single-element`: without it the code returns 2 instead of 0.

## Prerequisites

- Arrays and nested loops.
- Why `n` independent choices of two give 2ⁿ outcomes.
- Filling a list of counts from earlier counts.
- Taking a modulo at each addition.
