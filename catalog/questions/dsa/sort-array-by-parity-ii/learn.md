## Pattern

Two pointers that each move through one group of positions and never go back, fixing one mismatch at a time.

## Key insight

Each even index that is wrong needs one even value from an odd index. The odd pointer only moves forward, and every odd index it passes already holds an odd value, so nothing is lost.

## Questions that lead there

1. Scan from the front. What is the first thing that is wrong?
2. What kind of value has to go to that index?
3. Where could that value come from? Which indices should you search?
4. Once you find a spot, can you ever need to check an earlier odd index again?
5. So how far does the search for the next spot need to move each time?

## Traps

- **Exchanging with the wrong slot.** Ask: "What is in the odd slot before you exchange? Does it need to move?" Let them run `odd-swap-trap`.
- **Evens first.** Ask: "Why can't all the evens just go first?" Let them run `evens-first-trap`.
- **The limits.** Ask: "What is the parity of 0? Of 1000?" Let them run `zero-and-max`.

## Prerequisites

- Arrays with indices, including the parity of an index.
- Two pointers moving in the same direction.
