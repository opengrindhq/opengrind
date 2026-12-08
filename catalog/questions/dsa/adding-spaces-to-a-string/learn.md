## Pattern

A single forward pass that merges two sorted sequences: the characters and the positions.

## Key insight

The positions are sorted and refer to the original string, so you never need to move anything. Walking the string once and matching positions as you go places every space.

## Questions that lead there

1. What does each number in `spaces` refer to: a place in the original string, or a place in the growing output?
2. If you insert a space, what happens to the positions after it?
3. Which position is the next one that still has to be placed?
4. How many times does each character get visited in one forward walk?
5. What should you do with a position once you have placed its space?

## Traps

- **Shifting the positions.** Ask: "After one space is in, what is at index 3 now?" Let them run `naive-trap`.
- **Dropping position zero.** Ask: "What does a position of 0 ask for?" Let them run `zero-trap`.

## Prerequisites

- Strings as sequences of characters, and building output in a list.
- Walking two sorted sequences with a pointer.
