## Pattern

Walk two trees together, one pair of places at a time, and stop at the first pair that disagrees.

## Key insight

Two trees are the same when their tops match and their left subtrees and right subtrees are the same. Every place gives a pair, one node from each tree, and an empty place is a place too. Two empty places agree, and a node against an empty place does not.

## Questions that lead there

1. Show `question`. Both trees hold the same values. Are they the same tree? What differs?
2. So what should we compare, if not the lists of values? How do you find "the same place" in two trees?
3. What has to be true of the pair at one place for the trees to match there?
4. What if one tree has a node at a place and the other has nothing?
5. How could a queue of pairs visit every place? Show `pair-queue`, then step through it.
6. Why does the walk never look at the two empty pairs still waiting?
7. The check at a pair is the same as the check on the two pairs under it. How would you write that as a function that calls itself? Show `pair-check`, then step through it.
8. In what order do the calls visit the places, and when does an answer of false stop them?
9. How many calls can there be, and how deep can they go?

## Traps

- **Comparing only the values in order.** Ask whether two different shapes can read the same in order. Let them run `same-inorder-different-shape`.
- **Treating an empty side as a match.** Ask what the pair is when one tree has a node and the other has nothing. Let them run `missing-right-child`.
- **Comparing left with right.** Ask which child of q goes with the left child of p. Let them run `swapped-children`.
- **Looking only near the top.** Ask what happens if the trees differ only at the very bottom. Let them run `large-deep-chain-changed`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- Recursion: a function that calls itself on a smaller input and stops at an empty one.
- A queue: a line where items join at the back and leave from the front.
