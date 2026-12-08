## Pattern

One pass from left to right that keeps a short list of nodes still waiting for their place in the tree.

## Key insight

The newest value is always the rightmost one. So any smaller node that sits to its left can no longer be the top of its side. It has to hang under the new value, and the largest of those smaller nodes is the one that goes directly below it.

## Questions that lead there

1. Which value must be the root? What does that leave on each side?
2. Try building the left side and the right side separately. How much work does each step repeat?
3. When a new value arrives, which earlier values are now stuck to its left?
4. If several earlier values are stuck, which one should become the direct left child?
5. What is the one list you need to keep so you can find those values quickly?

## Traps

- **Popping only once.** A new value can be bigger than several waiting nodes. Ask what happens to the second one. Let them run `pop-two-trap`.
- **Keeping the wrong popped node.** The first node popped is the smallest of them. Ask which one should be the direct child. Let them run `first-popped-trap`.

## Prerequisites

- Binary trees: parents, left and right children, and building one from a list.
- Lists used as a last-in, first-out structure.
