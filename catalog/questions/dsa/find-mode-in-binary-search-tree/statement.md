You get the `root` of a search tree whose values may repeat. A mode is a value that appears at least as often as every other value in the tree. Return all the modes, in any order. When several values tie for the most appearances, return each of them once.

In this search tree, every value in a node's left side is smaller than or equal to the node's own value. Every value in its right side is larger than or equal to it.

<figure data-figure="question"></figure>

The picture shows the fourth example.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries may be left out.

Try to use no extra space beyond the list you return and what walking the tree needs.

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `-10^5 <= Node.val <= 10^5`
