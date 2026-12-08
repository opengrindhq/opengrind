A singly linked list holds whole numbers in order.

Work through the list two nodes at a time, starting from the front. In each pair of neighbours, the first node moves behind the second. The pairs keep their order relative to each other. If the list has an odd number of nodes, the last node has no partner and stays where it is.

Return the head of the new list. Rearrange the nodes themselves by changing their links. Do not copy values from one node into another.

## Constraints

- `0 <= number of nodes <= 100`
- `0 <= Node.val <= 100`
