## Pattern

Turn each item into a range, sort the ranges by where they start, then sweep once with a running maximum of the ends.

## Key insight

All slopes are equally steep, so a mountain is hidden exactly when another mountain's base holds its whole base. Read the bases by left end, longer first on a tie, and the furthest right end so far tells whether one does. Mountains with the same base hide each other, so count copies too.

## Questions that lead there

1. Show `question`. Why is the small mountain hidden, though its peak is on an edge and not inside?
2. A mountain peaks at `(px, py)`. How high is it at some other place `x`?
3. How would you count the visible mountains with no cleverness at all? Show `every-pair`, then step through it.
4. Which rows cost the most checks? How many checks is that for 100,000 visible mountains?
5. Show `bases-tell` up to the hidden peak. If a peak is inside the big mountain, where do its two slopes meet the ground?
6. Show the third mountain. If its base goes past the big one's base, can its peak still be hidden?
7. So which two numbers can replace the peak and the height?
8. Read the bases by where they start. What is left to compare with the ones already read?
9. What if two bases start at the same place? Which should be read first?
10. Show `sweep`, then step through it. Before each step, ask: does this base go past the red line?
11. Two mountains share one base, and neither is counted. Why does the red line still move?

## Traps

- **Reading the shorter base first when left ends match.** Ask: "Which of the two can hide the other?" Let them run `tie-left-trap`, then show the picture of the shorter base read first.
- **Counting copies as one mountain.** Ask: "Is either of two equal mountains visible?" Let them run `example-2`.
- **Skipping copies without moving the furthest right end.** Ask: "Can a mountain we don't count still hide another?" Let them run `example-4`.
- **Counting a base that ends exactly at the furthest right end.** Ask: "Where is its peak on the bigger mountain?" Let them run `border-touch` with `<` in the check of every pair, and `example-4` with `>=` in the sweep.
- **Sorting by where the peaks stand.** Ask: "Could a mountain further right be tall enough to hide this one?" Let them run `border-touch`.

## Prerequisites

- Sorting a list of pairs by one value, then by another when the first is equal.
- Keeping the largest value seen while walking a list once.
- Counting equal items with a hash map.
