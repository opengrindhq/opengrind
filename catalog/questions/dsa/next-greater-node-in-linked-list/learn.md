## Pattern

Keep the values still waiting for an answer, in order, and settle them as new values arrive.

## Key insight

A value waits until the first larger value after it appears. Waiting values can be kept in a stack, with smaller values on top, so each new value only looks at the top of the stack. Each value is pushed once and popped at most once.

## Questions that lead there

1. For one node, how far do you have to look? Is there a way to stop early?
2. When a new value arrives, which waiting nodes can it be the answer for?
3. If the waiting nodes are in the order they arrived, which ones are at the top?
4. What happens to a waiting node once a larger value settles it?
5. What is left on the stack at the end, and what is its answer?

## Traps

- **Counting an equal value as larger.** An equal value does not settle a node. Let them run `equal-not-greater`.

## Prerequisites

- Walking a linked list and reading each node's value.
- A stack as a list, with push and pop at the end.
- Thinking about the total work as a count of pushes and pops.
