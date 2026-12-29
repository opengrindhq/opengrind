## Pattern

Greedy matching of two lists by size, after one pass that turns each room's height into the limit a box really meets.

## Key insight

A room's limit is the lowest height from the mouth to that room. With limits in hand, the position of a room no longer matters: give the smallest box to the room with the lowest limit, and leave that room empty if even the smallest box is too tall.

## Questions that lead there

1. Show `question`. Room 3 is 6 high. Can the box of height 5 get there? What stops it?
2. What would you try first with two lists of heights? Show `own-height`, then step through it. Which pair can't really happen?
3. So what must you know about a room, besides its own height?
4. Show `limits` at its start. How tall a box can reach room 0? And room 1? Now step through it.
5. Room 2 is the tallest of all. Why does its limit not go up?
6. Do you need to look back at every earlier room to find the next limit?
7. Take the room with the lowest limit. If the smallest box doesn't fit there, can any box?
8. If the smallest box does fit, why is it safe to store it there?
9. Show `match`, then step through it. Why does the warehouse fill from the back?
10. In the last step, why does room 0 stay empty?

## Traps

- **Using each room's own height.** Ask: "Can a box of height 3 get past a room of height 1?" Let them run `short-room-blocks`.
- **Leaving the limits in room order, with the smallest box first.** Ask: "Which box takes the roomy space at the mouth, and what is left for the tall one?" Let them run `example-4`.
- **Moving to the next box when one doesn't fit.** Ask: "Could a later room still hold this box?" Let them run `example-4`, where the box of height 4 is too tall for one room and fits the next.
- **Reading past the last box.** Ask what the code compares with once every box is stored. Let them run `falling-rooms` in Python or Java, where it crashes.

## Prerequisites

- Sorting a list of numbers.
- Keeping the smallest value seen so far in a single pass.
- Saying why a greedy choice is safe, at least informally.
