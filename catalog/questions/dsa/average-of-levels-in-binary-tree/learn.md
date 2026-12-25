## Pattern

A walk over a tree that finishes one whole level before it starts the next, with one total and one count for each level.

## Key insight

When a level starts, the queue holds that level and nothing else. So its length then is how many nodes to add, and also what to divide the total by. Their children wait behind them, and become the next level.

## Questions that lead there

1. Show `question`. Which nodes are at depth 1, and what is their average? Does anything in the tree link 4 to 10?
2. With no cleverness at all, how could you average just the level at depth 2? How often would you pass the root if you did that for every level?
3. Suppose you hold every node at depth 1. Where are the nodes at depth 2?
4. Show `one-node` at its start. We take from the front and add children at the back. After node 3 is taken, which levels are in the queue?
5. So how do you know when a level is done? What could you count, and when? Now step through `one-node`.
6. When a level is done, which two numbers give its average? Show `level-averages`, then step through it.
7. Could you skip the count, and average each new value with the average so far? Try it on 3, 5 and 10, then step through `pair-fold`.
8. How large can the total of one level get? Which type can hold it?
9. How many times does each node join the queue? Which shape of tree makes the queue longest?

## Traps

- **Averaging two at a time.** Ask: "Does the first value on a level count as much as the last?" Let them run `bushy-unbalanced`, where 3, 8 and 20 give 12.75 and the true average is 10.33.
- **Adding up in a 32-bit integer.** Ask how large the total of two values can get. Let them run `overflow-sums`, where the total wraps to -2 and the average comes out as -1.
- **Checking the queue's length again on every pass.** Children join while the level is read, so the count must be taken once, first. Let them run `example-1`, where a child joins the root's total and the first average is 6, not 8.
- **Dividing by the number of places on the level.** A missing child is not a node, so it adds nothing to the count. Let them run `skewed-right`, where dividing by 1, 2, 4 and 8 gives 1, 1, 0.75 and 0.5.
- **Dividing whole numbers.** An integer division drops the fraction. Let them run `averages-fraction`, where the last average becomes 3, not 3.5.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth.
- A queue: add at the back, take from the front.
- Averages: a total divided by a count.
