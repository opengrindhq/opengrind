You are given the first node, `head`, of a linked list. Its values are the integers from `0` to `n - 1`, each used once, in any order. You are also given `nums`, a list of different values taken from the linked list, in any order.

Two values in `nums` are neighbours when their nodes are next to each other in the linked list. Values joined by a chain of neighbours form one component. A value with no neighbour in `nums` is a component on its own.

Return the number of components.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`, where `n` is the number of nodes in the list
- `0 <= Node.val < n`
- All node values are unique
- `1 <= nums.length <= n`
- `0 <= nums[i] < n`
- All values in `nums` are unique
