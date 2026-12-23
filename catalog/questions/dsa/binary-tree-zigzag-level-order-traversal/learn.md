## Pattern

Breadth-first search, one whole level at a time, with every other level's values written backwards.

## Key insight

The direction belongs to the written values, not to the nodes. Keep each level's nodes from left to right, so the next level is gathered in order. Then reverse only a copy of the values, on every other level.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are on the third level, from left to right? Then add the arrows. Which levels are written backwards?
2. Forget the directions. If you hold every node of the second level, where are the nodes of the third?
3. In what order must you read the parents, and each parent's children, to get the third level from left to right?
4. Now the second level must be written 9, 2. What could you turn around to get that? There are two choices: the nodes, or only their values.
5. Try turning the nodes around. Whose child joins the next level first? Show `nodes-turned`, then step through it. Which list is the first wrong one, and which step caused it?
6. So what should stay still, and what should turn around? Show `zigzag`, then step through it.
7. At its second step, what is written, and what does `next_level` hold? Why are they not in the same direction?
8. How do you know which way to write a level, and when does that change?
9. How many times is each node read? How many levels do you hold at once?

## Traps

- **Turning the nodes around too.** The second level looks right, so the slip hides. Ask: "After you reverse, whose children do you gather first?" Let them run `example-4`, where the third level comes out as `[4, 7, 1]`.
- **The root's direction.** Ask: "Which way is the first level written, and so the second?" Let them run `second-level-trap`.
- **Forgetting to switch.** Ask: "What changes between one level and the next?" Let them run `unbalanced-trap`.
- **Empty tree.** Ask what should come back when there are no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and the levels below the root.
- Building a list by adding at the back, and reversing a list.
- Plain level order: gathering each level from the one before.
