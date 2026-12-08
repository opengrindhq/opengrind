## Pattern

One pass over a list, comparing each item with the one before it that matches.

## Key insight

Only neighbouring 1s need checking. Count the zeros between two neighbours as the distance between them minus one.

## Questions that lead there

1. Take two 1s that touch. How many zeros lie between them?
2. How would you get that number from their positions?
3. If there are many 1s, how many pairs would you have to check?
4. Does a neighbour pair have to be checked against any other pair?
5. What single position do you need to remember as you walk the array?

## Traps

- **Counting the 1 itself as a gap.** Ask how many zeros lie between two 1s that sit side by side. Let them run `adjacent-pair-k1`.
- **Checking only the totals.** Ask whether a lot of zeros at the ends can make up for one short gap. Let them run `second-gap-bad`.

## Prerequisites

- Arrays and a single pass over them.
- Counting the positions between two indices.
