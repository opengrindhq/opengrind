## Pattern

A walk over a tree that finishes one whole level before it starts the next, with one total for each level.

## Key insight

When a level starts, the queue holds that level and nothing else. So its length then is exactly how many nodes to add. Their children wait behind them, and become the next level.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are on level 2, and what do they add up to? Does anything in the tree link 2 to 9?
2. With no cleverness at all, how could you add up just level 3? How often would you pass the root if you did that for every level?
3. Suppose you hold every node on level 2. Where are the nodes on level 3?
4. Show `one-node` at its start. We take from the front and add children at the back. After node 9 is taken, which levels are in the queue?
5. So how do you know when level 2 is done? What could you count, and when? Now step through `one-node`.
6. When a level is done, what must you remember about it?
7. Show `level-sums`, then step through it. Level 3 ties with level 2. Which one do you keep, and which comparison does that?
8. What should the first level be compared with? If they say 0, show `zero-start` and step through it.
9. How many times does each node join the queue? Which shape of tree makes the queue longest?

## Traps

- **Keeping the last of equal sums.** Ask: "Which level wins a tie?" Let them run `tie-smaller-level`, where `>=` returns 2 and the answer is 1.
- **Starting the best sum at zero.** Ask: "What if every level is negative?" Let them run `negative-climb`.
- **Checking the queue's length again on every pass.** Children join while the level is read, so the count must be taken once, first. Let them run `example-3`, where one child lands in level 1's total, both totals are 6, and it returns 1.
- **Assuming the widest level wins.** Ask whether more nodes always means a larger sum. Let them run `root-wins`.

## Prerequisites

- Binary trees: a node, its left and right children, and its level.
- A queue: add at the back, take from the front.
- Keeping the best value seen so far in one pass.
