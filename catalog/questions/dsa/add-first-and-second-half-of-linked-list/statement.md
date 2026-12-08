A singly linked list holds digits, one per node, in order from head to tail. Each node holds a single digit from 0 to 9.

Split the list into two halves. The first half is the nodes up to the middle, and the second half is the rest. When the number of nodes is odd, the middle node belongs to the first half.

Read each half as a whole number, with its head as the most significant digit. A half with no nodes counts as 0. Add the two numbers.

Return the sum as a new linked list, with the most significant digit at the head. The sum must have no leading zeros, except the number 0 itself. If the list is empty, return a list holding a single 0.

## Constraints

- `0 <= N <= 100000`, where N is the number of nodes
- Each node holds a digit from `0` to `9`
