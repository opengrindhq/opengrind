You are given the head of a singly linked list of integers. Values may repeat.

Build a class `Solution`:

- `Solution(head)` receives the head of the list.
- `get_random()` returns the value of one node, chosen at random. Every node must be equally likely on every call.

Each call is a fresh random choice. Earlier answers don't affect it. The list does not change between calls.

The picture shows the list and the calls of the first example.

<figure data-figure="question"></figure>

The answers are random, so yours may differ from the ones shown. The judge checks that every answer is a value from the list. When a short list gets many calls, it also checks that every value comes back at least once.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-10^4 <= Node.val <= 10^4`
- `get_random` is called at most `10^4` times
