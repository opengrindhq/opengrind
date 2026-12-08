A linked list is passed in through its first node. Its values are unique, and they are the integers from `0` to `n - 1` in some order. Alongside it comes an array `nums` of distinct values taken from the list.

Two values in `nums` are neighbours when they sit next to each other in the list. Values that are linked through a chain of neighbours form one component. A value that has no neighbour in `nums` is a component on its own.

Return the number of components.

## Constraints

- `1 <= n <= 10^4`, where `n` is the number of nodes in the list
- `0 <= Node.val < n`
- All node values are unique
- `1 <= nums.length <= n`
- `0 <= nums[i] < n`
- All values in `nums` are unique
