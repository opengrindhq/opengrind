## Pattern

Test each candidate number against a count, and let one pass over the data produce all the counts.

## Key insight

The number of values at least x falls as x rises. And x can never be larger than the list length, since no more than all the values can be at least x. So the candidates are 0 to n, and a single pass that tallies the values and then sums from the top gives the count for every candidate at once.

## Questions that lead there

1. What is the largest x that could possibly work? Why?
2. As x goes up, does the count of values at least x go up or down?
3. If you try every x one at a time, how much work is that for each one?
4. Can one pass over the values record how many fall at each size?
5. If you walk x from the top down, how do you get the count of values at least x without rescanning?

## Traps

- **Using greater-than instead of at-least.** Ask what happens to a value equal to x. Let them run `strict-trap`.
- **Only trying values that appear in the list.** Ask whether the answer has to be an element. Let them run `answer-not-element`.

## Prerequisites

- Lists and one pass over them.
- Counting values into buckets.
