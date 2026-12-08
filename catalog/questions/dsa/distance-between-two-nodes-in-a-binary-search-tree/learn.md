## Pattern

Search a binary search tree from the top until the two keys part, then count the steps down from there.

## Key insight

A node whose value lies outside the range between the two keys has both keys on one side of it, so the search goes that way. The first node inside the range is where the two paths part. Everything above it is shared, so only the steps below it count.

## Questions that lead there

1. Where do the paths from the root to the two keys first separate?
2. At the root, which way does each key go?
3. Do both paths pass through the root when the keys sit on the same side?
4. Once the paths part, how many steps is each key from that node?
5. Why are the steps above that node not added to the answer?

## Traps

- **Adding the two depths from the root.** Ask whether both paths always go through the root. Let them run `same-side-pair`.
- **Counting nodes instead of steps.** Ask what the answer is for two neighboring nodes. Let them run `two-nodes-minimum`.
- **Forgetting the root can be an endpoint.** Ask what happens when one key is the root. Let them run `root-and-child`.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- Walking down a tree while comparing values.
- Counting steps between two nodes.
