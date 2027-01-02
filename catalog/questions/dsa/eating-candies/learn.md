## Pattern

Simulation with two pointers: play the game exactly as written, with one index at each end of the row and one total for the move in progress.

## Key insight

One more candy changes the move's total by only its own size. Keep the total and compare it after every candy, and each candy is added once.

## Questions that lead there

1. Show `question`. Left takes the first candy. What must right do now, and when may right stop?
2. Does a player ever have a choice in this game? So what does the code need to work out on each move?
3. With no cleverness at all, how would you find how many candies a move takes? Show `count-again`, then step through it.
4. Stop at right's second try. The total is 3 and the last move was 3. Is the move over?
5. Look at the last column of the grid. How many times was that candy added, and did its size ever change?
6. You have a total for two candies. What is the least work that gives the total for three?
7. What do you need to remember between moves? Show `one-total`, then step through it.
8. Look at the last step. This move took less than the one before. Why is that allowed, and does it count as a move?
9. There is a loop inside a loop. How many times can the inner one run over the whole game?

## Traps

- **Stopping on a tie.** The move needs a strictly larger total. Ask: "Right has 2 and left took 2. Is right done?" Let them run `equal-run-seven`.
- **Dropping the last short move.** When the candies run out before the total is beaten, that move still counts, and its candies still go to the player. Let them run `big-first`.
- **Comparing with the wrong total.** The total to beat is the other player's last move, not everything they have eaten. Let them run `twelve-ones`.
- **Running past the other end.** The inner loop must also check that candies are left, or a candy is eaten twice. Let them run `ends-tie`.

## Prerequisites

- Reading a list by index from both ends.
- A loop inside a loop, with a condition that can stop either one.
