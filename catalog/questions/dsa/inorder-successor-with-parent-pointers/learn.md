## Pattern

Moving through a binary search tree in sorted order from one node, using only child and parent links.

## Key insight

The next larger value is in one of two places. If the node has a right subtree, it is the smallest value there: go right once, then left to the end. If not, climb. While you come up from a right child, the node is still the largest value in the part you have covered. The first parent you reach from its left child is the answer. If the climb passes the root, there is none.

## Questions that lead there

1. Show `question`. Without the root, which nodes can you reach from the given one?
2. How would you find the answer with no cleverness at all? Show `whole-walk`, then step through it.
3. How many of those visits had anything to do with the given node?
4. Now take a node that has a right side. Are the values there bigger or smaller than it? What about the bigger node above?
5. So which value on the right side do you want, and how do you walk to it? Show `smallest-on-the-right`, then step through it.
6. What if the node has no right side? Where can a bigger value be?
7. Climb from 48 in Example 4 and say each value aloud. Which node above is the first that can be the answer?
8. Could you tell that a parent is bigger without reading its value? Show `climb-by-side`, then step through it.
9. What does it mean if every step up comes from the right? Show `past-the-root`.

## Traps

- **Always returning the parent.** The parent is smaller when the node is its right child. Ask: "Which side of its parent does this node hang on?" Let them run `climb-several-levels`.
- **Only looking up.** The first bigger node above is too big when the node has a right side. Ask: "Can a value between those two sit under the node?" Let them run `right-subtree-beats-ancestor`.
- **Stopping at the right child.** It may have smaller values on its left. Ask: "Is the right child the smallest value on that side?" Let them run `right-then-left-twice`.
- **Comparing node numbers.** Stopping the climb at the first parent with a bigger node number instead of a bigger value. Ask: "What does a node's number tell you?" Let them run `example-4`.

## Prerequisites

- The search tree rule: smaller values on the left, bigger on the right.
- Visiting a search tree in order gives its values from smallest to largest.
- Walking a tree with a loop instead of recursion.
