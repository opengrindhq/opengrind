You are given a singly linked list of integers. Build a class that can return the value of a random node in that list.

Implement the class `Solution`:

- `Solution(head)` receives the head of the list and stores whatever it needs.
- `get_random()` returns the value of one node in the list. Every node must be equally likely to be picked on each call.

The list does not change between calls.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-10^4 <= Node.val <= 10^4`
- `get_random` is called at most `10^4` times
