## Pattern

Break the rod at its first piece. What remains is a shorter rod, so the answers for short rods are reused for longer ones.

## Key insight

Every plan for a rod starts with some first piece. What is left is a shorter rod, and its best total is the best total you already found for that length. So the best total for a rod is the best first-piece price plus that stored answer, over every possible first piece.

## Questions that lead there

1. What is the best total for a rod of length 1? Of length 2?
2. For a rod of length 5, which first piece would you sell? What rod is left?
3. Is the best price per inch always the piece to sell first? Try a rod where it leaves an awkward remainder.
4. If you knew the best total for every shorter rod, how would you price this one?
5. Is selling the rod whole ever the best plan? When?

## Traps

- **Taking the best price per inch.** Ask: "What does the remainder look like after the best-value piece?" Let them run `ratio-trap`.
- **Only one cut.** Ask: "Can three small pieces beat any two pieces?" Let them run `three-piece-trap`.
- **Forgetting the whole rod.** Ask: "What if the best plan is not to cut at all?" Let them run `uncut-wins`.

## Prerequisites

- Arrays and nested loops.
- Seeing a problem as a smaller copy of itself.
- Why a greedy choice can fail, at least informally.
