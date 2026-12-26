## Pattern

Finding the path between two nodes of a tree: climb from both of them to the node where the two ways up meet.

## Key insight

The path goes up from `a` to a meeting point and down to `b`. The meeting point is the lowest node above both, where a node counts as above itself. Record every parent once, and each climb only follows parents. The distance is the steps of the two climbs added together.

## Questions that lead there

1. Show `question`. Trace the path from `a` to `b` with a finger. Which way does it go first?
2. A node only knows its children. How would you find a node's parent with no preparation? What does that cost if you do it for every step up?
3. How could one walk over the tree save all those searches? Show `record-parents`, then step through it.
4. Now you can climb from any node. How do you find out where the ways up from `a` and `b` meet?
5. What should you write on each node as you climb from `a`? Show `two-climbs`, then step through it. Before the last step, ask what the distance will be.
6. Could you just add the two depths? Show `depth-sum`, then step through it. Which edge is counted that the path never uses?
7. On that same pair, where will the climb from `b` stop? Show `meet-lower`, then step through it.
8. Two nodes there are marked and above `b`. Why is the first one the right one?
9. What happens if `a` is above `b`? And if `b` is above `a`?
10. What does it cost, in time and in space?

## Traps

- **Adding the two depths.** Ask: "Does the path have to reach the root?" Let them run `same-subtree`.
- **Not marking a itself.** Ask: "What if a is the parent of b?" Let them run `parent-child`: without that mark, the climb from b goes past a.
- **Counting nodes instead of edges.** Ask: "How many edges join a node and its child?" Let them run `two-nodes`.
- **Walking the tree with recursion.** Ask: "How deep can the tree be, and how much call stack would that need?" No test catches this, so talk it through.

## Prerequisites

- Reading a binary tree: root, parent, child, edge.
- Visiting every node of a tree, one level at a time.
- Looking up a value in a hash map.
