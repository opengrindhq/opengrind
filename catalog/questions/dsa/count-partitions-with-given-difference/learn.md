## Pattern

Subset-sum counting. The total and the difference fix the sum of S1. Then a row of boxes counts the ways to reach it.

## Key insight

S1 adds up to the difference more than S2. Add the difference to S2's share and the two are equal, so the total plus the difference is the sum of S1 twice.

## Questions that lead there

1. Show `question`. How many choices of S1 are there for four values?
2. How would you count the good ones with no cleverness at all? Show `splits`, then step through it.
3. Look at the green rows. What is the same in each? What does one more value do to the number of rows?
4. What do the sums of S1 and S2 always add up to, whatever the split?
5. S2 is short of S1. What would make them equal? Show `twice`, then step through it. How big is the sum of S1?
6. What if that number of boxes is odd? Show `odd`, then step through it.
7. So what are we counting now? Keep one box for each sum up to the target. A new value goes to S1 or to S2. Which two counts make box `s`?
8. Show `boxes` and step through it. Why does each value go through the boxes from right to left? What does the 1 find in box 1?
9. What does a zero do to each count? Show `zeros`, then step through it.

## Traps

- **Skipping the odd check.** Ask: "Can the two sums differ by an even number if they add up to an odd one?" Let them run `parity-trap`.
- **Counting ways to make the difference itself.** Ask: "Is the sum of S1 the difference, or something else?" Let them run `diff-as-sum-trap`.
- **Skipping zeros.** Ask: "In how many groups can a zero go?" Let them run `all-zeros`.
- **A difference larger than the total.** Ask: "What is the largest difference any split can give?" Let them run `diff-too-big`.
- **Filling from left to right.** A value then reads a box it has already changed, and is used twice. Let them run `example-4`: it returns 3 instead of 2.

## Prerequisites

- Arrays and loops over values.
- Two equations with two unknowns.
- Filling a list of counts from earlier counts.
