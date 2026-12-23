## Pattern

A stack of the survivors so far. A new asteroid can meet only the one on top, so every meeting happens there.

## Key insight

A left-moving asteroid must get past the nearest survivor before it can reach the next. So it meets the survivors that move right from the newest back, until it is destroyed or none is left.

## Questions that lead there

1. Show `question`. Which way does each asteroid move, and which two meet first?
2. In general, which two neighbours can meet? What about an orange one followed by a blue one?
3. How would you find the answer by hand, with no cleverness? How often might you read the row again?
4. Now bring the asteroids in one at a time, from the left. A new one moves right. Can it meet anything already here?
5. A new one moves left. Which survivor does it meet first, and why not one further left?
6. Show `survivors`, then step to the `-8`. It wins its meeting. What happens to it now?
7. Step to the `-3`. It beats the `1`. Is it finished? What does it meet next?
8. After the tie, what is left of the `-3`? Step on: why does the `-2` meet nothing?
9. Where in the list did every change happen? What do we call a list used that way?
10. How many meetings can there be in the whole run, if each destroys at least one asteroid?

## Traps

- **Stopping after one meeting.** Ask: "It won. What is next to it now?" Let them run `cascade-trap`. The one-meeting picture shows the same run.
- **Letting a tie destroy only one asteroid.** Ask: "They are the same size. How many are gone?" Let them run `tie-trap`.
- **Making a left-mover meet another left-mover.** Ask which way the top moves before they compare sizes. Let them run `all-left`.
- **Adding an asteroid that was destroyed.** Ask what joins the survivors after a bigger one wins. Let them run `example-4`.

## Prerequisites

- Lists: adding, removing and reading at the end.
- A loop inside a loop, with a condition that stops the inner one.
