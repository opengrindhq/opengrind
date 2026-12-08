## Pattern

A stack that remembers one extra fact for each entry, so a question about the whole stack is answered in one step.

## Key insight

Store, next to each value, the smallest value at or below it. Push then needs only the new value and the entry under it. Pop removes both entries together, so the entries left behind are exactly as they were before the value arrived.

## Questions that lead there

1. Push 2, then 5, then 1. What is the smallest value now? What if you pop the 1?
2. Which values does the answer depend on after a pop?
3. If a single variable holds the smallest value, what does pop have to do to it?
4. What extra fact could you store with each entry so pop never has to look again?
5. What happens to that fact when two copies of the smallest value are on the stack?

## Traps

- **Single variable for the minimum.** Ask: "After you pop the smallest value, where is the new smallest?" Let them run `min-goes-away`.
- **Copies of the minimum.** Ask: "If one -1 leaves, is the minimum still -1?" Let them run `copies-of-minimum`.

## Prerequisites

- Stacks and their push and pop operations.
- Designing a class with several methods.
- Reasoning about constant time per call.
