## Pattern

Dynamic programming over points, from both sides of a fixed point. A Fenwick tree over the y values then finds the best earlier count quickly.

## Key insight

Point `k` cuts the path in two. Everything before it is lower left, and everything after it is upper right, so any first part fits any second part. Find the longest of each on its own, add them, and take 1 off for point `k`.

## Questions that lead there

1. Show `question`. Can you find an increasing path through the purple point? Can you find a longer one?
2. Where can the points before point `k` lie? Where can the points after it lie? Show `cut-at-k` one stage at a time.
3. Does your choice for the first part limit your choice for the second?
4. Take any point. Which points can come just before it in a path?
5. If you knew the longest path ending at each of those, what would this point get? In what order should you take the points?
6. Show `before-by-pairs`, then step through it. Before each step, ask for the new count. Why does point 2 not help point 3?
7. Show `after-by-pairs`, then step through it. How do the two counts of point `k` give the answer? Why take 1 off?
8. How many pairs is that for 100,000 points?
9. Going by rising x, every stored point is already further left. What is the only thing left to check?
10. If the counts were stored by y, which stretch would each point read? Show `blocks` one stage at a time.
11. Show `two-sweeps`, then step through it. Before each step, ask what the blue blocks give. Why is nothing stored when point 2 is done in the first sweep?
12. In the second sweep, why do the ranks run from the highest y down?

## Traps

- **Returning the longest path anywhere.** Ask whether that path visits point `k`. Let them run `chain-avoids-point`.
- **Counting point `k` twice.** Ask what a single point should give. Let them run `one-point`.
- **Letting points with the same x follow each other,** often by storing one count before the other point has read. Let them run `two-share-an-x`.
- **Letting points with the same y follow each other.** Ask whether the path still rises. Let them run `isolated-point`.

## Prerequisites

- Lists, sorting and nested loops.
- The longest increasing subsequence helps, but isn't needed.
- For the last approach: writing a number as a sum of powers of two.
