## Pattern

Simulation with a visited set: play the game by its rules, and remember who has had the ball.

## Key insight

Whole laps of the circle change nothing, so the remainder by `n` turns any throw into one sum. A mark for each friend shows the first repeat at once, and that is where the game ends.

## Questions that lead there

1. Show `question`. Friend 1 throws first. Who has the ball after round 1, and after round 2?
2. How would you play this with no cleverness at all? Show `walk-places`, then step through it.
3. What do you need to remember to know when the game is over?
4. In the last round the ball moves eight places round seven friends. Where else could a shorter throw have put it?
5. So what part of a long throw matters, and what sum gives you that part?
6. Show `jump` at its start. Why is every number in one column the same friend? Then step through it.
7. Searching a list of catchers takes longer as it grows. What could you keep for each friend instead?
8. Can the game go on forever? At most how many rounds can there be?
9. What goes wrong if we never check for the second catch? Show `no-stop`, then step through it.

## Traps

- **Playing on after the second catch.** Ask what happens in the real game once a friend catches the ball again. Let them run `ten-friends-step-one`.
- **Taking the remainder of friend numbers that start at 1.** Ask which friend gets the number 0. Let them run `example-2`.
- **Not marking friend 1 at the start.** Ask who has had the ball before the first throw. Let them run `ten-friends-step-one`.
- **Throwing the same distance every round.** Ask how far the ball goes in round 2. Let them run `example-2`.
- **Ending the game when the ball flies past someone who had it.** Ask who catches a throw. Let them run `example-2`.

## Prerequisites

- Loops and arrays.
- The remainder of a division, written `%`.
