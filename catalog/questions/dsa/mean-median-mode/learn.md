## Pattern

Basic statistics: a sorted copy gives the median, a single pass over equal neighbours gives the mode, and a common factor puts each fraction in lowest terms.

## Key insight

After sorting, the middle is one lookup and equal values sit next to each other, so every statistic comes from one pass. Each fraction must be reduced by the greatest common divisor of its top and bottom, and the tie rule picks the smallest tied value.

## Questions that lead there

1. How would you find the middle of a list that is not in order yet?
2. When the count is even, which values make up the median, and how would you write their average as a fraction?
3. How can you tell two values are equal, and where do equal values end up after sorting?
4. If two values appear equally often, which one does the statement want?
5. What do the top and bottom of a fraction have in common, and how could you remove it?

## Traps

- **Skipping the reduction.** Ask whether 6/2 and 3/1 are the same answer under the statement. Let them run `reduce-trap`.
- **Taking one middle value for an even count.** Ask what the median of 1 and 2 should be. Let them run `even-median-trap`.
- **Taking the first value to reach the top count.** Ask which of the tied values the statement wants. Let them run `first-seen-trap`.

## Prerequisites

- Sorting a list and reading its middle.
- Counting equal items in one pass.
- Greatest common divisor by repeated remainders.
