## Pattern

Many stacks sharing one pool of slots. The hard part is not the stacks themselves. It is handing slots out and taking them back cheaply.

## Key insight

A slot freed by pop is as good as a new one. If you track the unused slots and each stack's top, every push and pop only touches a few links, with no searching.

## Questions that lead there

1. If every stack had its own fixed part of the array, what would go wrong?
2. What does a pop leave behind in the array?
3. How could a later push find a slot that is free right now?
4. Where does a stack's top come from after a push, and where does it go after a pop?
5. Besides its value, what do you need to remember about each slot?

## Traps

- **Fixed parts per stack.** Ask what happens when one stack is busy and the rest are idle. Let them run `fixed-split-trap`.
- **Counting slots up and never reusing them.** Ask what the next push should use after a pop. Let them run `no-reuse-trap`.
- **Popping an empty stack.** Ask what should come back when nothing is on top. Let them run `one-slot-empty`.

## Prerequisites

- Arrays and index arithmetic.
- Chains of indices, where each entry names the next one.
- Writing a small class that keeps its own state.
