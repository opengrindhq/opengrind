## Pattern

Answer many questions about one fixed tree. Spend work up front on a table of precomputed jumps, so each question costs a few steps instead of a long climb.

## Key insight

Any number of steps is a sum of powers of two. If each node already knows where it lands after 1, 2, 4, 8 and so on steps, a question needs only one jump per set bit.

## Questions that lead there

1. What does one question cost if you walk up the parent links one at a time? What happens with 50,000 questions on a chain?
2. Which parts of the work are the same for every question? Could that work be done once?
3. If you stored where every node lands after 1 step, how would a 2-step question be answered?
4. How can each new level be built from the level before it, without touching the level being built?
5. Write k in binary. What does each set bit tell you to do?
6. When the climb passes the root, what should a later jump do?

## Traps

- **Checking the root too early.** Ask: "When k equals the depth of the node, where are you standing?" Let them run `two-nodes`.
- **Filling the table in label order.** Ask: "Is the parent's entry ready when you need it?" Let them run `reversed-chain`.
- **Starting the climb from a node that has no parent.** Ask what a jump from -1 would read when a higher bit of k is still set. Let them run `past-root-more-bits`.

## Prerequisites

- Rooted trees and the parent array.
- Binary numbers, and how a number splits into its set bits.
- Building a table one level at a time.
