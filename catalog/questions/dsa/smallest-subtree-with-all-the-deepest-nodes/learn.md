## Pattern

Work up a tree from the leaves, where each subtree hands its parent two things at once: its height, and the answer for that subtree.

## Key insight

The higher side of a node holds every deepest node below it, so that side's answer is this node's answer too. When both sides are equally high, each holds some of them, so only this node holds them all.

## Questions that lead there

1. Show `question`. Which nodes are the deepest, and which subtree would you pick?
2. The whole tree always holds every deepest node. What would let you leave half of it out?
3. One side of a node is higher than the other. Can the shorter side hold a deepest node?
4. Both sides are equally high. What do you lose if you go down one of them? Show `walk-down`, then step through it.
5. At the second step of that picture, which nodes are measured again?
6. What could each node hand to its parent, so that nothing is measured twice?
7. Is the height enough on its own, or does the parent need one more thing? Show `hand-up`, then step through it.
8. Node 3 hands up a top of its own. Why does the root ignore it?
9. What should an empty side hand up, and what does that make a node with no children do?
10. What if the deepest nodes are in different branches? Show `tie-at-root`, then step through it.

## Traps

- **Keeping the last deepest node you reach.** Ask: "What if there is another one in a different branch?" Let them run `two-deep-branches`.
- **Going to one side on a tie.** Writing "at least as high" where "higher" is needed does this. Ask what the other side holds. Let them run `balanced-tie`.
- **Following the side with more nodes.** Ask whether more nodes always means deeper. Let them run `size-decoy`.
- **Returning the parent of a single deepest node.** Ask what the smallest subtree is when there is only one deepest node. Let them run `example-2`.

## Prerequisites

- Binary trees, and how a tree is written in level order.
- Recursion on a tree that returns a value to the parent.
