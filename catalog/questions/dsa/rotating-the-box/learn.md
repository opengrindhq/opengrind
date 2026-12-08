## Pattern

Walk each row once from one end, remembering where the next stone can land.

## Key insight

Once the crate is turned, a stone stops only at the floor, an obstacle, or a stone below it. In the original row that means stones pile toward one end and stop at obstacles. One remembered spot tells you where each stone lands.

## Questions that lead there

1. Picture one row of the crate after the turn. Which way do its stones fall?
2. In the original row, which end do the stones move toward?
3. If you walk the row from that end, what stops a stone?
4. Where does a stone go when it meets an obstacle? Where does the next stone go after it?
5. What single position do you need to remember as you walk?

## Traps

- **Stones passing obstacles.** Ask what stops a stone at an obstacle. Let them run `obstacle-trap`.
- **Stones landing on each other.** Ask where the next stone should go after one lands. Let them run `stone-pile`.
- **Turning the wrong way.** Ask which side of the original row becomes the floor. Let them run `example-1`.

## Prerequisites

- Two-dimensional arrays and index arithmetic.
- Seeing a rotation as a change of rows and columns.
