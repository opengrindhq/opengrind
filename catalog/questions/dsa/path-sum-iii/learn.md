## Pattern

Turn the sum of a path into a difference of two running totals, then count matching totals as you walk the tree.

## Key insight

The sum of the nodes between an ancestor and the current node is the current running total minus the running total at that ancestor. So for each node, one lookup finds every ancestor that completes a matching path.

## Questions that lead there

1. How many downward paths could end at one node?
2. If you know the sum from the root to a node, how do you get the sum of a path that starts lower?
3. Which earlier running totals should you look up, and how many times can each one occur on the current path?
4. What should the count be before the first node is visited?
5. When the walk leaves a node, what must happen to the counts?
6. Why does the approach work the same way on a skewed tree and a balanced one?

## Traps

- **Only paths from the root.** Ask: "Does a path have to start at the root?" Let them run `inner-start`.
- **Forgetting the empty total.** Ask: "Which running total stands for the path that starts at the root?" Let them run `root-match`.

- **Leaving old totals behind.** Ask: "When the walk leaves a node, what happens to its total in the counts?" Let them run `stale-sibling`.

## Prerequisites

- Depth-first traversal of a binary tree, with the recursion or an explicit stack.
- Hash maps with counts, and the prefix-sum idea from arrays.
