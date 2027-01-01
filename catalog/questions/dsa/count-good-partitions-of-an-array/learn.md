## Pattern

Greedy reach, then counting free choices. One pass keeps the furthest place the current piece must stretch to, using a table of last positions. Each place a cut is allowed doubles the count.

## Key insight

A gap can be cut exactly when no value on its left has a copy on its right. That never depends on the other cuts, so every free gap is an independent choice: cut or join. Keeping the furthest last position of the values passed finds all the free gaps in one walk, and the answer is 2 raised to their number.

## Questions that lead there

1. Show `question`. The first value is a 7. Which cuts does that value rule out?
2. Take one gap. What makes a cut there bad? Does it matter where the other cuts are?
3. Say a gap is free. How many choices does it give? Show `choices`, then step through it. What does each free gap do to the count?
4. How would you test a gap with no cleverness? Show `every-gap`, then step through it.
5. Look at the blue rows in `every-gap`. Which positions are read more than once? With 100,000 different values, how many reads is that? So what could you work out once?
6. Show `spans` up to the tinted stretches. Which gaps does no stretch cross? Then show the blocks.
7. As you walk, what one number tells you whether a piece can end here?
8. Show `sweep`, then step through it. At position 2 no 7 comes later. Why can't a piece end there?
9. At the end there are three green boxes. Why does the count double only twice?

## Traps

- **Looking only at the value beside the cut.** Ask: "The 4s are finished here, but what about the 9?" Let them run `crossing-values`.
- **Counting the end of the array as a free gap.** Ask: "How many gaps does one value have?" Let them run `one-value`.
- **Adding one for each free gap instead of doubling.** Ask: "If two gaps are free, how many ways can you set both?" Let them run `rising-primes`.
- **Taking the remainder only at the end.** In C++ or Java the product overflows long before. Let them run `distinct-max`.

## Prerequisites

- Walking an array with an index, and tracking a running maximum.
- A hash map from each value to a position.
- Multiplying independent choices, and taking a remainder after each step.
