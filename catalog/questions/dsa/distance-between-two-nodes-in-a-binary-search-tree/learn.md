## Pattern

Call the two given values the keys. Walk down a binary search tree while both keys are on the same side. Where the paths part, start counting steps to each key.

## Key insight

If a node is larger than both keys, or smaller than both, the paths from the root to the keys take the same step there. The first node from `low` to `high`, both ends included, is the split point. The path between the keys never goes above it, so only the steps below it count.

## Questions that lead there

1. Show `question`. Trace the path between the two nodes with a finger. How many steps does it take, and how many nodes are strictly between?
2. How would you answer without using the order of the values? How many nodes might each search look at?
3. Show `part-then-count` at its start. The root is 8 and the keys are 1 and 7. Which side is each key on? What can you say about the other side?
4. Now the node is 3. Which side is each key on? Why must the path go through 3?
5. The step from 8 to 3 is on the way from the root to both keys. Is it on the path between them?
6. Step through the rest. Where does each walk start, and when does it stop?
7. What if one key is the node itself? How many steps does that walk take?
8. Show `count-from-root`, then step through it. Which step is counted twice? When would this idea give the right answer?
9. How many nodes can the walks visit on a balanced tree? On one long chain?

## Traps

- **Adding the two depths from the root.** Ask which steps both walks take. Let them run `same-side-pair`.
- **Counting nodes instead of steps.** Ask for the answer when one node is the other's child. Let them run `two-nodes-minimum`.
- **Checking for strictly between.** Ask where the walk should stop when the node is one of the keys. Let them run `root-and-child`.
- **Forgetting to order the keys.** Ask what happens to the range when the first key given is the larger. Let them run `example-2`.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- Walking down a tree by comparing values.
- The height of a tree, and how it differs between a balanced tree and a chain.
