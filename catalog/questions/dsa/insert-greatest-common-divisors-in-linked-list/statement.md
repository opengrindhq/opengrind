You are given the head of a singly linked list. Each node holds a positive integer.

Between every pair of neighbouring nodes, insert a new node. The new node holds the greatest common divisor of the two neighbouring values, meaning the biggest positive whole number that divides each of them exactly.

Return the head of the list after all the insertions. A list with a single node gets no insertions.

## Constraints

- The number of nodes is in the range `[1, 5000]`.
- `1 <= Node.val <= 1000`
