## Pattern

Walk two trees together with one recursive function, taking the same turns in both.

## Key insight

Once the node at a spot is settled, its left side is a smaller merge of the two left sides, and its right side a smaller merge of the two right sides. Where one tree is empty there is nothing to add, so the other tree's part is returned whole.

## Questions that lead there

1. Show `question`. What will the top of the merged tree hold? What about the spot under it on the left?
2. What are all the cases a single spot can be in?
3. The two roots are added. What work is left on the left side? On the right side?
4. How is that work different from the question we started with?
5. Suppose one tree has nothing at a spot. What should the merged tree have there, and below there?
6. Show `overlay`, then step through it. Before each step, ask what the green spot will put in the merged tree.
7. Why does no call ever look at the 7, or at the 9?
8. What if both trees are empty at a spot? Does the code need a check of its own for that?
9. What goes wrong if an empty side always returns the first tree's side? Show `lost-side`, then step through it.
10. Which spots make more calls? So how many calls can there be, for trees of `n1` and `n2` nodes?

## Traps

- **Returning the first tree whenever a side is empty.** Ask: "Which side should come back when only the second tree has a node?" Let them run `disjoint-branches`, then step through the picture of the lost side. `first-empty-tree` catches it at the very top.
- **Keeping only one right child.** Ask: "What if both trees have a right child on the same spot?" Let them run `skewed-right`.
- **Reading a child before checking for an empty side.** Ask what the left child of an empty tree is. Let them run `example-2`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- Recursion: a function that calls itself on a smaller input and stops at an empty one.
