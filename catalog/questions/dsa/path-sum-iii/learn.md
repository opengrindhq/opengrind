## Pattern

A prefix sum on a tree: keep the running total from the root, and a map of how many times each total occurs above the current node.

## Key insight

A path's sum is the running total at its end, minus the running total just above its start. So one look in the map, for the current total minus the target, counts every matching path that ends at this node.

## Questions that lead there

1. Show `question`. Where may a path start, and where may it end?
2. Fix the node where a path ends. Where can it start? Show `every-path`, then step through it.
3. Which additions are done again and again, and how bad is that on a chain of 1,000 nodes?
4. Say you know the total from the root down to a node. How do you get the sum of a path that starts lower? Show `difference` up to the running total, then the total taken away.
5. You stand on a node and know its total. What must the total above the start be for the path to match?
6. How could you know how many nodes above have that total, without climbing?
7. For a path that starts at the root, what is the total above it? What must the map hold before the first node?
8. Show `walk`, then step through it. What happens to a node's total when the walk leaves the node?
9. Node 6 looks for total 3, and node 2 had total 3. Why is that not a match? Show `stale-total` to see the wrong count.

## Traps

- **Only paths from the root.** Ask: "Does a path have to start at the root?" Let them run `inner-start`.
- **Forgetting the 0 at the start.** Ask: "Which running total is above the root?" Let them run `root-match`.
- **Leaving old totals in the map.** Ask: "When the walk leaves a node, can its total still help anyone?" Let them run `stale-sibling`.
- **Adding the total before the look-up.** Ask: "With a target of 0, what does a node find if its own total is already in the map?" Let them run `zero-tree`.

## Prerequisites

- Depth-first search of a binary tree, with recursion or a stack.
- Hash maps that hold counts.
- Prefix sums on an array help, but the lesson can build the idea from the tree.
