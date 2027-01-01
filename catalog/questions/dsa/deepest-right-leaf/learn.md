## Pattern

A walk over a tree that finishes one whole level before the next, with each node carrying its depth and a flag from its parent.

## Key insight

Levels are read from the top down, and each one left to right. So every right leaf met later is deeper, or as deep and further right, and it replaces the answer.

## Questions that lead there

1. Show `question`. Which leaves are right leaves? What did you have to look at to decide?
2. If you hold only the node itself, can you tell that it is a right child? Who can tell you?
3. With no cleverness, how would you find the rightmost right leaf at depth 2 alone? What about every other depth?
4. Show `walk-per-depth`, then step through it. Which nodes does each walk pass again? When may it stop?
5. A walk has just reached every node at one depth. Where are the nodes one level down?
6. So when you read a node, what two things do you do with it? Where must its children wait?
7. Show `level-walk`, then step through it. Node 7 is read after 8. Why does it win, although it is smaller?
8. Then 3 is read, at the same depth as 7. Which of the two is further right? How do you know from the order alone?
9. The last node read is 10, the deepest leaf of all. What should happen to `best`?
10. What would change if the test were `>` instead of `>=`? Show `leftmost-tie` after they answer.
11. How many times is each node read? Which tree makes the line of waiting nodes longest?

## Traps

- **Keeping the first right leaf of a tie.** Ask what the code does when a second one sits at the same depth. Let them run `rightmost-tie-trap`.
- **Counting any leaf.** Ask: "It has no children, but which side is it on?" Let them run `left-deeper`, where the deepest leaf is a left child.
- **Counting a right child that has children.** Let them run `right-spine-trap`, where the only right child is not a leaf.
- **Counting the root.** Ask whose right child it is. Let them run `example-2`, a tree of one node.
- **Looking only at the deepest level.** Ask what to return when that level has no right leaf. Let them run `example-3`.
- **Going right at every node.** Ask whether the deepest right leaf must lie on that path. Let them run `left-deeper`.
- **Breaking a tie by value.** Ask what the statement says decides a tie. Let them run `example-4`, where the smaller value wins.
- **Walking from the root for every depth.** Ask how many levels a chain has. Let them run `spine-path`.

## Prerequisites

- Binary trees: a node, its left and right children, a leaf, and depth.
- A queue: add at the back, take from the front.
- Keeping the best answer seen so far.
