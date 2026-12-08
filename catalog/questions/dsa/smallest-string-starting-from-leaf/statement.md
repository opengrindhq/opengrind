Each node of a binary tree holds a number from 0 to 25. The number stands for a lowercase letter: 0 is `a`, 1 is `b`, and so on up to 25 for `z`.

A leaf is a node with no children. Every leaf spells a word: read the letters from that leaf up to the root, ending at the root's letter.

The input is a tree, passed in as its root node. Return the smallest word that any leaf spells, in dictionary order. A word that is a prefix of another word counts as the smaller one.

## Constraints

- The number of nodes is in the range [1, 8500].
- `0 <= Node.val <= 25`
