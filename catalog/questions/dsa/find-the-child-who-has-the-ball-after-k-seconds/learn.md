## Pattern

Act the walk out first, then notice that it starts over. Once a walk starts over, only your place inside one trip matters.

## Key insight

The ball goes from child 0 to child `n - 1` and back in `2 * (n - 1)` seconds, and then the same trip starts again. Whole trips change nothing. On the way out, the seconds into the trip give the child. On the way back, the seconds left in the trip give the child.

## Questions that lead there

1. Show `question`. Who has the ball after one second, and after three? Where does it go next?
2. How would you act this out in code? What do you have to remember from one second to the next?
3. Show `walk`, then step through it. At which seconds does the ball turn around? Where does the trail start to copy itself?
4. With four children, how many passes take the ball from child 0 to child 3? How many bring it back?
5. Who has the ball after one whole trip? After two? What does that say about a very large `k`?
6. Show `way-out`, then step through it. How do you write "seconds into the trip" in code?
7. The ball is 4 seconds into a trip of 6. Is it going out or coming back? How many seconds until child 0 has it?
8. Show `way-back`, then step through it. Why do the seconds left tell you the child?
9. What do the two rules say when the ball is exactly at the far end?

## Traps

- **A trip of `2 * n` seconds.** That counts children, not passes. Ask: "Who passes to whom on the way out?" Let them run `three-children-three-seconds`.
- **Treating the line as a circle.** `k % n` sends the ball from the last child straight to child 0. Ask: "Are they neighbours?" Let them run `three-children-three-seconds`.
- **Using the place on the way back too.** Returning `k % trip` names a child past the end of the line. Let them run `five-children-turnaround`.
- **Turning only at the far end.** In a walk, the ball runs off the line at child 0. Let them run `example-1`.

## Prerequisites

- A loop that keeps two variables up to date.
- Remainders: what is left after taking out whole groups.
