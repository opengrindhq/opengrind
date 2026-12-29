Insert the values of `arr` into an empty binary search tree, one at a time, in the order they appear in the array. The first value becomes the root. Each later value walks down from the root: it goes left when the node it meets holds a larger value, and right when the node holds a smaller value. It takes the first empty spot it reaches.

<figure data-figure="question"></figure>

Return the maximum depth of the finished tree. The root has depth 1, a child has one more than its parent, and the depth of the tree is the largest depth of any node.

## Constraints

- `1 <= arr.length <= 10^5`
- Each integer from 1 to `arr.length` appears in `arr` exactly once, in any order.
