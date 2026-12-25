You are given `keys`, a list of integers in strictly increasing order, and `freq`, where `freq[i]` is how many times `keys[i]` is searched.

Build a binary search tree that holds every key once. For each key, the keys in its left subtree are smaller and the keys in its right subtree are larger. The tree may have any shape. The root is at level 1, its children are at level 2, and so on.

A key costs its search count times its level. A tree costs the sum over all its keys.

<figure data-figure="question"></figure>

Return the smallest cost of any such tree.

## Constraints

- `1 <= keys.length <= 200`
- `freq.length` equals `keys.length`
- `-10^9 <= keys[i] <= 10^9`
- `keys` is strictly increasing
- `0 <= freq[i] <= 10^4`
