## Pattern

One pass over the array, checking each 1 against the last 1 before it.

## Key insight

The gap of two 1s is the number of boxes between them. A wider pair's gap holds a neighbouring pair's gap whole, so it is never shorter. Only neighbouring 1s need checking, and one kept position is enough for that.

## Questions that lead there

1. Show `question`. Which 1s are neighbours here, and how many zeros lie between each pair of neighbours?
2. How would you get that number from the two positions? Try it on two 1s that touch.
3. With no cleverness at all, how would you check the whole array?
4. Show `every-pair`, then step through it. In the second step the two 1s are not neighbours. Could that gap be the shortest one?
5. About how many pairs is that when the array holds 18,000 1s?
6. So which pairs are worth measuring? How many of those end at each 1?
7. What do you need to keep as you walk the array?
8. Show `walk`, then step through it. Why is the pair 0 and 7 crossed out?
9. Show `short-gap`. What does `last` hold before the first 1, and why can the walk stop early?
10. Show `off-by-one`, then `totals`. Each version is wrong. What does each one miss?

## Traps

- **Comparing the position difference with k.** Ask: "Two 1s touch. How far apart are their positions, and how many zeros lie between them?" Let them run `adjacent-pair-k1`, then show the picture of the position difference.
- **Counting all the zeros together.** Ask: "Can a wide gap make up for a short one?" Let them run `second-gap-bad`, then show the picture that counts zeros together.
- **Starting last at 0.** Ask: "Is there a 1 at position 0 before you have read it?" Let them run `leading-trailing-zeros`.
- **Measuring every pair on a long array.** Ask how many pairs 18,000 1s make. Let them run `spaced-ones`.

## Prerequisites

- Arrays and a single pass over them.
- Counting the boxes between two positions.
