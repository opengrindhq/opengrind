## Pattern

One pass that keeps the largest number so far and a count that restarts when it changes.

## Key insight

Losers go behind everyone who hasn't played, so challengers come in the order of the list. A number that has lost can never win again, because later champions are only larger. So keep just the champion and its streak. If the list ends before anyone has `k` wins, the champion is the largest number and wins the game.

## Questions that lead there

1. How would you play the game exactly as the rules say? Show `rounds`, then step through it.
2. Look at the bottom row of `rounds`. In what order do the challengers come? Why?
3. A number has just lost. Can it win a round later?
4. So what do you need to remember between rounds? Show `walk`, then step through it.
5. A challenger beats the champion. What is its streak now?
6. The list is over and nobody has `k` wins. Who is the champion, and what happens in the next round? Show the last step of `walk`.
7. Is the answer always the largest number? Show `early-stop`, then step through it.
8. How does the work change when `k` is a billion?

## Traps

- **Giving the first number a win before it plays.** Ask: "How many rounds has the first number won before round 1?" Let them run `trap-k-equals-one`.
- **Starting a new champion at 0.** Ask: "Which round did it just win?" Let them run `streak-resets-several-times`.
- **Returning -1 when the list ends.** Ask: "Is the game over just because everyone has played?" Let them run `trap-no-streak-in-pass`.
- **Always returning the largest number.** Ask whether the largest number always gets to play. Let them run `winner-before-max`.

## Prerequisites

- Walking through an array once.
- Keeping the largest value seen so far.
