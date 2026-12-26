## Pattern

Count each player's moves before the game starts, then compare the two totals. No game is played out.

## Key insight

The edge pieces of a run can never be removed, so every piece inside the run stays removable until its owner takes it. No move changes the other player's options. Each player's total is fixed from the start, and Alice, who goes first, needs strictly more.

## Questions that lead there

1. Show `question`. Which pieces can Alice take right now, and which can Bob take?
2. How would you find the winner with no cleverness at all? Show `play`, then step through it.
3. When Alice takes a piece, which two pieces become neighbours? What did that change for Bob?
4. How long could playing it out take with 100,000 pieces?
5. In a run of four A pieces, which ones can never leave, whatever happens?
6. So how many moves does that run give Alice, and does the order matter? Show `count`, then step through it.
7. Why can two runs of A, with B pieces between them, never join?
8. Alice goes first. Who is stuck first when both have the same number of moves?

## Traps

- **Comparing the number of pieces.** Ask: "In the row A, A, B, can Alice move at all?" Let them run `more-pieces-trap`.
- **Giving the end pieces a second neighbour.** Ask whether the first piece of the row can ever be removed. Let them run `wrap-trap`.
- **Counting a long run as one move.** Ask: "How many pieces can Alice take from a run of five?" Let them run `long-run-vs-short`.
- **Giving Alice the win on a tie.** Ask who has to move once both have used everything. Let them run `example-3`.

## Prerequisites

- Reading a string by position, and looking at a character's two neighbours.
- Games in turns: who goes first, and who loses when stuck.
