## Pattern

A game where one simple fact about the position repeats every two turns. Find the fact that keeps one player safe, and there is no game left to play.

## Key insight

With an even count and a nonzero XOR, some erase always leaves a nonzero XOR. The other player then faces an odd count, and gets stuck by the last number at the latest. So Alice wins when the XOR starts at 0 or the count is even.

## Questions that lead there

1. Show `question`. What is the XOR of an empty board, and so who loses when one number is left?
2. Both rules mention XOR 0. Can you say them as one rule about the player to move?
3. How would you find the winner of a small board with no cleverness? Show `every-game`, then step through it.
4. How many orders of erasing are there for 1,000 numbers?
5. Call an erase safe if it leaves a nonzero XOR. What happens to a player with no safe erase?
6. Four numbers, and their XOR isn't 0. Could all four erases leave 0? Show `one-copy-left` up to the four erases.
7. In how many rows does each number appear? What happens to them when all the rows are XORed together? Now show the rest of the picture.
8. What changes in that argument with an odd count?
9. If Alice starts with an even count, what count does she face on her next turn? Show `one-game`, then step through it.
10. So which two facts about the starting board decide the winner? Show `two-checks`, then step through it.
11. Can Alice win with an odd count? Show `zero-at-start`, then step through it.

## Traps

- **Checking only the count.** A board can start at XOR 0 with an odd count. Let them run `zero-xor-odd-count`.
- **Checking only for XOR 0.** Two different numbers never start at 0, but Alice wins. Let them run `two-distinct`.
- **Saying a nonzero XOR wins.** That is the rule of another XOR game, played on piles. Here it fails with three numbers. Let them run `example-1`.
- **Treating the empty board as a loss for the player to move.** Its XOR is 0, so that player wins. In the full search this flips the answer for a single number. Let them run `single-odd`.

## Prerequisites

- XOR of integers: the order doesn't matter, and a number XOR itself is 0.
- Recursion over the moves of a small game.
- Telling even from odd with a remainder.
