You are given the head of a singly linked list. Each node holds one digit from 0 to 9.

Split the list into two halves, keeping the order of the nodes. When the number of nodes is odd, the middle node belongs to the first half.

<figure data-figure="question"></figure>

Read each half as a number, with its first node as the most significant digit. A half may start with zeros. A half with no nodes counts as 0.

Add the two numbers. Return the sum as a new linked list, with the most significant digit at the head and no leading zeros. If the sum is 0, return a list holding a single 0. So an empty list also gives a single 0.

## Constraints

- `0 <= N <= 100000`, where N is the number of nodes
- Each node holds a digit from `0` to `9`
