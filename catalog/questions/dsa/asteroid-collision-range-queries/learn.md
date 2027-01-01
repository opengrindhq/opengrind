## Pattern

A stack of the survivors so far, started empty for each query. A new asteroid can collide only with the one on top.

## Key insight

A left-moving asteroid must get past the nearest survivor before it can reach the next. So it fights the right-movers from the newest back, until it is destroyed or none is left. Which asteroids it meets depends on the range, so every query is played out afresh.

## Questions that lead there

1. Show `question`. Which way does each asteroid move, and which neighbours in the first row are heading into each other?
2. Look at the `-4` in both rows. Which asteroid can it meet in the first query but not in the second?
3. So could you play out the whole row once and use that for every query?
4. How would you find one query's answer by hand, with no cleverness? Show `rescan`, then step through the first query.
5. What does each scan read again that hasn't changed? How many scans can a range of 1,000 need?
6. Now bring the asteroids in one at a time, from the left. A new one moves right. Can it hit anything already here?
7. A new one moves left. Which survivor does it meet first, and why not one further left?
8. Show `sweep`, then step to the first `-4`. It beats the `3`. Is it finished?
9. Step to the `-2`. The two are the same size. How many are gone?
10. Step into the second query. What must happen to the survivors before it starts?
11. Where in the list did every change happen? What do we call a list used that way?
12. How many collisions can one query have, if each destroys at least one asteroid?

## Traps

- **Playing out the whole row once.** Ask: "The one that destroyed it is outside this range. What happens now?" Let them run `example-3`.
- **Carrying survivors into the next query.** Ask what the second query should start with. Let them run `example-1`.
- **Letting a tie destroy only one asteroid.** Ask: "They are the same size. How many are gone?" Let them run `tie-trap`.
- **Stopping after one collision.** Ask: "It won. What is next to it now?" Let them run `long-climb`.
- **Adding an asteroid that was destroyed.** Ask what joins the survivors after a bigger one wins. Let them run `extreme-sizes`.

## Prerequisites

- Lists: adding, removing and reading at the end.
- A loop inside a loop, with a condition that stops the inner one.
