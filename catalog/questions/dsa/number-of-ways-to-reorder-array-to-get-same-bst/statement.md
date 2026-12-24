`nums` holds each integer from 1 to `n` exactly once. Insert its values one by one, in order, into an empty binary search tree. Each value starts at the root and moves left when it is smaller than the node it meets, right when it is larger. It becomes a new node at the first empty place it reaches.

Other orders of the same values may build exactly the same tree. Count them, leaving out `nums` itself.

The count can be very large, so return it modulo 10^9 + 7. If no other order builds the tree, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `nums` holds every integer from 1 to `nums.length` exactly once.
