## Pattern

Matching items that cancel each other as they meet, where the nearest candidate always meets first.

## Key insight

A left-mover only ever meets right-movers that stand to its left. Of those, the nearest one still in play is the one it meets first. So the right-movers still in play form a stack, and each collision only ever touches the top.

## Questions that lead there

1. Which pairs of robots can ever meet? Does a left-mover standing to the left of a right-mover ever meet it?
2. If you walk from left to right, when you reach a left-mover, which right-movers are behind it?
3. Among those, which one does the left-mover meet first?
4. When a collision leaves a robot standing, what happens to the robot that stays in play, and what happens to the one that does not?
5. Why must the answer come back in input order, when the work is done in position order?

## Traps

- **Pairing in input order.** Ask: "Robot one is at position 5 moving right, and robot two is at position 1 moving left. Do they meet?" Let them run `reversed-trap`.
- **Equal healths.** Ask: "After a tie, how many robots are still on the line?" Let them run `tie-pair-trap`.
- **The winner keeps its health.** Ask: "The robot that wins, what health does it have after the collision?" Let them run `no-drop-trap`.

## Prerequisites

- Sorting items by a key, and keeping the original index.
- A stack, and popping from the top only.
