## Pattern

Scanning a sequence once and keeping a running cost, updated one step at a time instead of recomputed from scratch.

## Key insight

Moving the closing time by one hour changes the penalty by one, and only the hour just passed is involved. A running total updated one hour at a time gives every penalty in a single pass.

## Questions that lead there

1. What does the penalty look like when the shop closes at hour 0?
2. When the closing hour moves one hour later, which hour changes status?
3. Does a customer in that hour push the penalty up or down, and why?
4. Once you have every penalty, what do you still need to remember?
5. If two closing hours have the same penalty, which one does the problem return?

## Traps

- **Closing after the last customer.** Ask: "What do the quiet hours before that customer cost you?" Let them run `last-customer-trap`.
- **Latest on a tie.** Ask: "The problem asks for the earliest hour. Which one does your rule keep on a tie?" Let them run `tie-trap`.

## Prerequisites

- Single passes over a string with a running value.
- Reasoning about what changes when an index moves by one.
