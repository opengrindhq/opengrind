## Pattern

Try each possible answer from the largest down, and stop at the first one that some pair can reach.

## Key insight

If two elements are both multiples of `d`, their GCD is at least `d`. So the largest `d` with two multiples in the list is the answer. Values go up to 100,000 only, so we can count how many elements have each value and look up `d`, `2d`, `3d` and so on.

## Questions that lead there

1. Show `question`. Which pairs can you make, and what is the GCD of 6 and 9?
2. Show `every-pair`, then step through it. What does one blank cell stand for, and how do you know none is missed?
3. How many pairs are there for 10,000 elements? What makes that too slow?
4. Two elements are both multiples of `d`. What does that tell you about their GCD?
5. Can a GCD be larger than either element? So which candidate should you try first?
6. Show `walk-down` at its start. What does the lower row say about the list?
7. Step through `walk-down` to candidate 6. Which cells turn blue, and why is one element not enough?
8. Step to the end. Why can no larger GCD have been missed?
9. Which candidate always works, whatever the list?
10. How many cells does candidate `d` look up? What do they add up to over all candidates?
11. Show `top-two`, then step through it. Why does the pair of largest values lose?

## Traps

- **Taking the two largest values.** Ask: "Must two large values have a large GCD?" Let them run `top-two-trap`.
- **Dropping equal elements.** Ask: "Are two equal elements at different positions a pair?" Let them run `distinct-values-trap`.
- **Comparing neighbours only.** Ask: "Must the two elements be next to each other?" Let them run `adjacent-trap`.

## Prerequisites

- The greatest common divisor (GCD) of two numbers, and how to work it out.
- Counting how many times each value appears, with an array.
- The multiples of a number, and stepping through them.
