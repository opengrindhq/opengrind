## Pattern

A stack of the right-movers still in play, built while walking the line in order of position. Each left-mover meets only the one on top.

## Key insight

A left-mover must get past the nearest right-mover on its left before it can reach the next. So who meets whom depends on the order along the line, not on the time.

## Questions that lead there

1. Show `question`. Which two robots meet first, and why those two?
2. In general, which two neighbours can meet? What about an orange one followed by a blue one?
3. How would you play it out by hand? Show `closest-pair`, then step through it.
4. Each step read the whole line again. How much work is that for 100,000 robots?
5. Now take only the robot at 5. Which robots stand in its way, and which must it meet first?
6. Does it matter to that robot when the ones at 7 and 8 meet?
7. So walk the line from left to right. A robot moves right. Can it meet anything we have passed?
8. A robot moves left. Which waiting robot does it meet, and what happens if it wins? Show `waiting-pile`, then step to the robot at 5.
9. That robot started with the same health as the robot at 2. Why is their collision not a tie?
10. What do we call a pile where you add and remove only at the top?
11. The healths must come back in the order given. How do you keep track of that?
12. How many collisions can there be in the whole walk, if each removes at least one robot?

## Traps

- **Taking the robots in list order.** Ask: "The first is at 5 moving right, and the second at 1 moving left. Do they meet?" Let them run `reversed-trap`. The list-order picture shows the same run.
- **A tie that removes only one robot.** Ask: "Their healths are equal. How many are left?" Let them run `tie-pair-trap`.
- **The winner keeps its health.** Ask: "It won. What is its health now?" Let them run `no-drop-trap`.
- **Stopping after one collision.** Ask: "It won. Who is in its way now?" Let them run `example-3`.
- **Returning the healths in line order.** Ask which robot was listed first. Let them run `example-2`.

## Prerequisites

- Sorting indices by a value, so each robot keeps its place in the input.
- Lists: adding, removing and reading at the end.
