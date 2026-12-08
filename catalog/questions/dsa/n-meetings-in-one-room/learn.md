## Pattern

Choose a set of items that do not overlap, picking greedily in a sorted order.

## Key insight

Sort by when each meeting finishes. The meeting that ends first leaves the most room for the rest, so taking it is never worse than taking any other meeting that overlaps it.

## Questions that lead there

1. If you could only take one meeting, which would you pick?
2. Does a meeting that runs for a long time cost you more than one that ends early?
3. Two meetings sit inside one long meeting. Which choice leaves more room?
4. What order would let you decide each meeting once, from left to right?
5. Does a meeting starting exactly when another ends overlap with it?

## Traps

- **Taking the earliest start.** Ask: "What if the first meeting runs all day?" Let them run `long-first-trap`.
- **Taking the shortest meeting.** Ask: "Can a short meeting sit across two others?" Let them run `short-middle-trap`.
- **Touching meetings.** A meeting that starts when another ends is overlapping. Let them run `touch-chain`.

## Prerequisites

- Sorting a list by a key.
- Keeping one running value while walking a sorted list.
