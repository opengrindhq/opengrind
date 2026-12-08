## Pattern

Simulate a stream in order, and keep one pointer into the target that says which value is needed next. Each number either matches the pointer and stays, or it is pushed and popped again.

## Key insight

The stack only ever has to match the target at the end of the work, so the numbers that stay are exactly the target values, in order. Every other number from the stream is a gap that must be pushed and then popped. And the process ends at the last target value, so the stream never needs to go past it.

## Questions that lead there

1. Which numbers from the stream stay on the stack at the end? How do you know?
2. What must happen to a number that is not in the target?
3. Once the stack holds the last target value, what is left to do?
4. How far through the stream do you need to read to reach the last target value?
5. How would you know, at each stream number, whether it is the next target value?

## Traps

- **Reading on to n after the last target value.** Ask: "The statement says to stop at once. Where should you stop?" Let them run `run-to-n-trap`.
- **Forgetting the gap at the start.** Ask what happens to 1 when the target starts at 2. Let them run `skip-one-trap`.

## Prerequisites

- Stacks: push, pop, and reading the top.
- Walking a sorted list with one pointer.
