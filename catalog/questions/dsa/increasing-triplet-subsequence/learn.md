## Pattern

A single scan that keeps the best candidates seen so far, so it never looks back over the list.

## Key insight

Once a value has something smaller before it, the smallest value that has that property is the only one worth remembering. If a later value beats it, a rising triple exists. Two markers are enough.

## Questions that lead there

1. Write the three-loop version out loud. How many triples does a 500,000-value list have?
2. Pick one middle value. What must be true about the values on its left, and on its right?
3. If you know the smallest value before a position, what does that tell you about a value at that position?
4. Can you keep only the best candidate for "a smaller value before me" and the best candidate for "a rising pair"?
5. When a value is larger than the best pair's top, what does that prove?

## Traps

- **Looking only at neighbours.** Ask: "Must the three values sit side by side?" Let them run `trap-adjacent`.
- **Counting equal values as rising.** Ask: "Is 4, 4, 4 a rising triple?" Let them run `trap-plateau`.
- **Stopping at the first rise.** A rise of two is not enough. Ask what the third value needs. Let them run `equal-pairs`.

## Prerequisites

- Arrays and a single left-to-right pass.
- Running minimum and maximum values.
- Reasoning about which earlier values can still matter.
