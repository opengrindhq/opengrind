## Pattern

Walk through the row once, settling one spot at a time and never revisiting what is already settled.

## Key insight

A swap can only move the partner into place. If you fix the pairs from left to right, each fix touches only seats that are still open, so an earlier settled pair never has to be reopened. Every swap then settles one couple, and that is as good as any other order.

## Questions that lead there

1. Look at the first two seats. If they hold two different couples, which seat should the partner of the first person be in?
2. Which seats does a swap touch? Can it touch a seat you already settled?
3. What do you need to know to find a partner quickly, and how would you keep that up to date after each swap?
4. How many swaps does it take to settle a loop of three couples, if each swap settles one?
5. Is there ever a reason to settle a later pair first?

## Traps

- **Counting the couples that are apart.** Ask: "Can one swap settle two couples?" Let them run `one-swap-trap`.
- **Stopping after one fix.** Ask whether the rest of the row still has couples apart after the first swap. Let them run `loop-of-six`.
- **Forgetting the map.** After a swap, is the stored seat of each person still right? Let them run `two-loops`.

## Prerequisites

- Arrays and swapping two elements.
- Using a map from a value to its position.
- Saying why a local choice can be safe, at least informally.
