## Pattern

Walk down a search tree with one comparison per node, and keep the best candidate seen so far.

## Key insight

A node bigger than `p` beats everything on its right, so keep it and look left for something smaller. A node that is not bigger than `p` is ruled out with everything on its left, so go right. The last node kept is the answer.

## Questions that lead there

1. Show `question`. Which values are bigger than `p`'s value, and which of them is the smallest?
2. If all the values were in order, where would the answer be?
3. How does a search tree give you its values in order? Show `list-in-order`, then step through it.
4. How many nodes did that visit to find one?
5. Start at the root instead. It is bigger than `p`. Could it be the answer? Could anything on its right beat it?
6. So where could something better be?
7. Now you are at a node that is not bigger than `p`. What does that rule out, and where do you go?
8. Show `keep-candidate`, then step through it. Why is a new candidate always smaller than the old one?
9. What if `p` has no right side? Show `turned-left-above`, then step through it.
10. What does the walk return when `p` is the largest value?

## Traps

- **Stopping at p.** The answer can be on p's right. Ask what the walk does when it reaches p. Let them run `right-subtree-min`.
- **Taking p's right child.** Something smaller can sit on that child's left. Let them run `right-subtree-min` as well.
- **Forgetting that there may be no answer.** When nothing is bigger, no candidate is kept and the answer is null. Let them run `largest-has-none`.

## Prerequisites

- The order of a binary search tree: left is smaller, right is larger.
- Walking down a tree with a loop.
