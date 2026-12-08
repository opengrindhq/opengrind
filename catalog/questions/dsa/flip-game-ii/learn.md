## Pattern

Two players take turns, and the one who cannot move loses. Find out who wins from the start.

## Key insight

A game split into parts that do not touch can be scored part by part. Each part gets one number, and the parts combine by a simple rule that says whether the whole game is won.

## Questions that lead there

1. What does a losing position look like?
2. If you can't see a winning line, is it still worth trying every move? How long would that take?
3. After a move, do the two sides of the new minuses still interact?
4. How could a block of pluses of one length be scored from shorter blocks?
5. How do you combine the scores of blocks that do not touch?

## Traps

- **Counting pairs for parity.** Three pluses have two pairs, but the first player still wins. Let them run `edge-three-pluses`.
- **Looking one move ahead.** A win may need several moves to set up. Let them run `edge-seven-pluses`.
- **Mixing up the split.** The two parts of a block of n pluses have lengths i and n minus 2 minus i, not i and n minus i. Let them run `edge-pair` and `edge-blocks-of-two`.

## Prerequisites

- Recursion and the idea of searching every line of play.
- XOR of integers, and what a result of zero means.
- Why independent parts of a game can be scored separately.
