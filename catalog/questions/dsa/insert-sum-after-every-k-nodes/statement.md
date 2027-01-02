You are given the head of a singly linked list of integers and a positive integer `k`.

Split the list into groups of `k` nodes, starting from the head. After each group, insert one new node that holds the sum of the group's values. New nodes never count as part of a group.

If fewer than `k` nodes are left at the end, they form a last, shorter group. It gets a sum node too. If no nodes are left over, nothing extra is added.

<figure data-figure="question"></figure>

Return the head of the list. If the list is empty, return an empty list.

## Constraints

- `0 <= length of the list <= 500000`
- `-1000 <= value <= 1000`
- `1 <= k <= 1000000`
