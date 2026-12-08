Write a binary tree as one string by listing its nodes in preorder: visit a node, then everything in its left branch, then everything in its right branch. Each real node is written as its value. Each empty spot where a child could go is written as `#`. The items are separated by commas.

Given such a string `preorder`, return `true` if it is a valid listing of some binary tree written this way, and `false` otherwise. A tree with no nodes is written as a single `#`. Do not build the tree. Every item is either a whole number or `#`, and the text never has an empty item, such as two commas in a row.

## Constraints

- `1 <= preorder.length <= 10^4`
- Each real value is a whole number from 0 to 100.
