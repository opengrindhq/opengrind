## Pattern

Two pointers, one in each string, both walking from the left and stopping only at pieces.

## Key insight

A piece steps only into an empty cell, so the pieces keep their order. The first piece of start must become the first piece of target, and so on. Each pair must be the same letter, and the piece must be able to travel that way: an L to the left, an R to the right, or not at all.

## Questions that lead there

1. Show `question`. Which moves can you make in start right now?
2. Can an R ever get past an L that stands to its right? Why not?
3. So which piece of target must the first piece of start become? And the second?
4. You have one such pair. What must be true for the piece to get from its cell in start to its cell in target?
5. How would you find the partner of the third piece with no cleverness at all? Show `rescan`, then step through it.
6. Look at the coloured cells at the last step of `rescan`. Which cells are read again and again? What does that cost for 100,000 cells?
7. The partner of one piece is found. Where can the next partner be? Show `walk`, then step through it.
8. The letters match, but the line leans the wrong way. What then? Show `wrong-way`, then step through it.
9. The two letters differ. Can later moves fix that? Show `wrong-order`, then step through it.
10. What if one string has a piece left and the other has none?
11. Every pair passes. In what order could you make the moves so that no piece blocks another?

## Traps

- **Comparing only the order of the pieces.** Ask: "Which way would the R have to go?" Let them run `wrong-way-later`.
- **Pairing each L with an L and each R with an R.** Ask: "Can the R get past the second L?" Let them run `crossing-later`.
- **Stopping when one string runs out.** Ask: "Which piece has no partner?" Let them run `extra-piece` and `start-extra-piece`.
- **Turning the check round for L.** Ask: "Is an L's cell in target to its left or to its right?" Let them run `lone-left-wrong-way`.
- **Asking every piece to move.** Ask: "Does a piece have to move at all?" Let them run `lone-left-same`.

## Prerequisites

- Reading a string by position.
- A loop that moves two positions at different speeds.
