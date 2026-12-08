You are given keys in strictly increasing order and, for each key, how many times it is searched. Build a binary search tree that holds every key exactly once, so that each key's left descendants are smaller and its right descendants are larger. The root is at level 1, its children are at level 2, and so on.

The cost of one key is its search count times its level. The cost of a tree is the sum of these costs over all keys.

Return the smallest cost of any binary search tree built from these keys.

## Constraints

- `1 <= keys.length <= 200`
- `freq.length` equals `keys.length`
- `-10^9 <= keys[i] <= 10^9`
- `keys` is strictly increasing
- `0 <= freq[i] <= 10^4`
