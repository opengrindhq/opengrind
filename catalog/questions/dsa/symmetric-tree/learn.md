## Pattern

Walk the two sides of one tree together, one pair of places at a time, and stop at the first pair that differs.

## Key insight

Folding the tree lays each place on the left on one place on the right. Folding swaps left and right, so a left child meets a right child. A pair of equal nodes leads to two smaller pairs, the outer one and the inner one. An empty place is a place too, and it matches only another empty place.

## Questions that lead there

1. Show `question`. Fold this tree down the middle. Which node does each node land on?
2. Is it enough that every level's values read the same backwards? Show `level-gaps`, then step through it.
3. What did that idea throw away on the bottom level?
4. Suppose you had a copy of the tree with every node's children swapped. How would that answer the question? Show `copy-check`, then step through it.
5. The copy's far left place shows a place of the original tree. Which one? So do you need the copy?
6. In the tree itself, which places do you compare first?
7. Those two are equal. Which two pairs come next, and why does a left child go with a right child?
8. What do you answer when both places of a pair are empty? When only one is?
9. Now show `fold-pairs`, then step through it. When is the pair under the root done?
10. How many pairs can there be, and how many calls are open at once?

## Traps

- **Checking each level's values as a palindrome.** Ask: "Do the empty places have to line up?" Let them run `same-side-children`.
- **Comparing only the root's children.** Ask what must match below them. Let them run `shallow-match`.
- **Pairing left with left.** Ask whether that checks for a mirror or for two equal sides. Let them run `all-twos-same-side`.
- **Reading a value from an empty place.** Ask what happens when the root has one child. Let them run `left-child-only`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- Recursion: a function that calls itself on a smaller input and stops at an empty one.
