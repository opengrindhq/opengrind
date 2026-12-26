You are given a list `arr` of different whole numbers, each at least 2. The list can be in any order. Build binary trees from its values. Every node holds one value from the list, and a value may be used as many times as you like.

A node with no children is a leaf, and its value can be any value from the list. Any other node has exactly two children, a left one and a right one. Its value must equal the product of its two children's values. Left and right matter: swapping the two children gives a different tree. Two trees are the same only if they have the same shape and the same value at every node.

Count the different trees you can build, and return the count modulo 1000000007.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 1000`
- `2 <= arr[i] <= 10^9`
- Every value in `arr` is different.
