## Pattern

Divide and conquer: choose how many nodes go on each side of the root, make every tree for each side, then join every pair. Keep the finished list for each size, because the same sizes come up again.

## Key insight

A full tree with more than one node is a root with two smaller full trees. A full tree always has an odd number of nodes, so only odd shares can work. The sides don't affect each other, so every left tree goes with every right tree.

## Questions that lead there

1. Show `question`. Why are there exactly two trees for 5 nodes?
2. Take 7 nodes. Once the root is placed, how many are left, and who gets them?
3. Show `shares` at its first stage. Which of these rows can't work?
4. Can a full tree have 2 nodes, or 4? Why is the number always odd? Step to the end of `shares`.
5. With 1 node on the left and 5 on the right, how many trees can you make? Show `pairs` at its first stage.
6. How many come from 3 and 3? How many from 5 and 1? Step through the rest of `pairs`.
7. How would you find all the trees for a side of 5? What question is that, and when does the asking stop?
8. While finding the trees of 7 nodes, how often is size 3 asked for?
9. Show `reuse`, then step through it. What happens at a green box, and why is it safe?
10. Why is no tree missing, and why does none appear twice?

## Traps

- **Only the even share.** Ask: "Must both sides be the same size?" Let them run `seven-nodes`: 1 tree comes back instead of 5.
- **Leaving out the mirrored trees.** Trying only left sides no larger than the right one loses trees. Let them run `example-1`: 1 tree comes back instead of 2.
- **Joining the sides in step.** The first left tree with the first right one, the second with the second, and so on drops pairs. Let them run `seven-nodes`: 3 trees come back.
- **Allowing one missing child.** Counting an empty side as a tree gives nodes with a single child. Ask what a full tree with 4 nodes would look like. Let them run `four-nodes`: the answer is an empty list, but 14 trees come back.

## Prerequisites

- Binary trees: root, children and leaves.
- A function that calls itself and returns a list.
- Two nested loops that join every item of one list with every item of another.
