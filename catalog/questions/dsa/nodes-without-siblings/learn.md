## Pattern

A depth-first walk over a tree that decides about the children while standing at their parent. The parent has links to both of them, and they have no link back.

## Key insight

A sibling has the same parent, so it can only be in that parent's other slot. A child is lonely, meaning it has no sibling, exactly when the other slot is empty. One walk visits every parent, so it decides about every node except the root.

## Questions that lead there

1. Show `question`. Which nodes share a parent? Is 12 a sibling of 9?
2. Standing at the node 9, can you tell whether it has a sibling? Which node can?
3. How could you find each node's parent with no link up? Show `search`, then step through it. What do the looks cost on a big tree?
4. A walk visits every parent anyway. What could you decide while you are there?
5. What does each case say: both slots filled, exactly one filled, both empty?
6. Show `walk`, then step through it. Why is 9 reported, although its parent's left slot is the empty one?
7. When 9 is taken, it is already reported. Why does the walk still check its slots?
8. Why does the walk never report the root, with no special check for it?
9. Show `left-side`, then step through it. Which nodes does this shortcut miss, and why?
10. Show `leaves`, then step through it. Does a node's own children tell you anything about its sibling?
11. Why does the walk never miss a node or report one twice?

## Traps

- **Checking one side only.** Ask what happens when the lonely child hangs on the right. Let them run `right-skew`.
- **Reporting leaves only.** Ask whether a lonely node can have children of its own. Let them run `left-chain`.
- **Reporting the root.** Ask which slot the root is in. Let them run `two-nodes`.
- **Telling nodes apart by value.** Ask what happens when a child holds the same value as the root. Let them run `twin-values`.

## Prerequisites

- Binary trees: root, parent, child, leaf, and a list with `null` for a missing child.
- Visiting every node with a stack or a queue.
