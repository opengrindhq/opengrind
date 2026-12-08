## Pattern

Sort first, then scan from opposite ends so each step rules out a whole run of candidates.

## Key insight

Once the lengths are in order, fix the longest side. If the two ends can reach past it, then every length between the left end and the one before the right end can too, so the whole run counts at once and the right end moves in.

## Questions that lead there

1. How many sets of three positions does the brute force check for 1000 lengths?
2. For a set, which two lengths must you compare, and which one is the longest?
3. Once the lengths are in order, which length is the longest in a set you fix?
4. If the two shorter lengths already reach past it, what about the lengths between them?
5. And if they don't reach, what can you say about the shorter length?
6. So what can you drop each time, and how many steps does one longest side take?

## Traps

- **Checking only neighbours.** Ask whether a short length and a far one can still make a triangle. Let them run `trap-consecutive`.
- **Counting equal sums.** Ask what a triangle needs when the two short sides match the long one. Let them run `trap-equal-sum`.
- **Forgetting a single length.** One length makes no triangle at all. Let them run `single-length`.
- **Equal lengths in a row.** When the same length repeats, every set using it still needs the sum test. Let them run `zero-and-ties`.

## Prerequisites

- Sorting and reading a sorted list from both ends.
- Counting the sets of three positions in a list, and seeing why a count of pairs can be added in one step.
