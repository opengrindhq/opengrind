## Pattern

Work from the divisor's side: each element value visits its multiples, like a sieve, and each group looks up its answer.

## Key insight

Finding which elements divide a size takes a search. Finding which sizes an element divides takes only jumps: the value, twice the value, and so on. Sizes are at most 100,000, so every possible size can have its own box.

## Questions that lead there

1. Show `question`. Take the group of size 6. Which elements fit it, and which one does it get?
2. How would you answer one group with no cleverness? Show `every-check`, then step through it.
3. Which group cost the most checks, and why? How many checks could 100,000 groups and 100,000 elements need?
4. Turn it round. Take the element with value 3. Which group sizes does it fit, up to 8? Did you have to test every size?
5. Two elements have value 2. Can the later one ever be an answer? What about an element bigger than every group? Show `first-index`, then step through it.
6. Now each value offers its index to the sizes it divides. If a box already has an index, which one should stay? Show `fill-sizes`, then step through it.
7. Box 8 was filled by value 2, then changed by value 4. Why?
8. What is left to do for each group? Show `read-answers`.
9. If all values from 1 to M appear, how many visits is that: M + M/2 + M/3 and so on?

## Traps

- **Taking the last fit.** Ask: "You found one that fits. Can a later one have a smaller index?" Let them run `last-match-trap`.
- **Overwriting a box without comparing.** Values arrive by size, not by index. `last-match-trap` catches this too: group 30 ends with the wrong index.
- **Keeping the last index of a repeated value.** Let them run `repeated-elements`.
- **Dividing the wrong way round.** 24 is a multiple of 8, but it doesn't divide 8. Let them run `bigger-element-never-fits`.
- **A value with no box.** An element can be bigger than the largest group. Without a check, `bigger-element-never-fits` reads past the end.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- Using a value as an index into a list.
