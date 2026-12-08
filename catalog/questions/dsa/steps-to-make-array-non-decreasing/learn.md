## Pattern

A process that removes things in rounds, where each element's fate depends on the elements in front of it. Simulating the rounds is correct, but the same answer can be read off in one left-to-right pass.

## Key insight

An element can only be removed after the things between it and the nearest bigger value on its left have gone. So its removal round is one more than the latest removal round among those things. Once an element has been popped, its round is settled and never changes again.

## Questions that lead there

1. If you simulate, how many rounds can there be for 100,000 numbers, and how much work does each one do?
2. Pick one element. What decides when it goes? Who is its neighbour in round 1, and who is it in round 2?
3. What happens to an element's neighbour when the element in front of it goes?
4. Which earlier elements matter for one element, and which can be ignored?
5. If an element sits behind several smaller values, which one's removal round sets its own?
6. How could you keep track of the elements that are still waiting, as you move from left to right?

## Traps

- **Treating an equal neighbour as a blocker.** Ask: "Is a 5 right after a 5 ever removed?" Let them run `equal-pair`.
- **Using the last popped element.** Ask: "When several elements wait behind you, which one is the slowest?" Let them run `ladder-with-ties`.

## Prerequisites

- Arrays and a single left-to-right pass.
- A stack and what it means to pop from it.
- Comparing neighbours, and treating equal values with care.
