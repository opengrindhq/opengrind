## Pattern

Walk each row once from the end that becomes the floor, remembering where the next stone can land.

## Key insight

After a clockwise turn, the right end of each row is the floor. So stones slide right along their row, and whatever stops a stone is to its right. Read the row from the right and one remembered spot tells you where each stone lands.

## Questions that lead there

1. Show `question`. The top row has a tint. Where does it go after the turn, and which of its ends is at the bottom?
2. How would you let the stones fall with no cleverness at all? Show `sweeps`, then step through it.
3. How many sweeps could a stone need if the crate has 500 columns? How many cells does each sweep read?
4. Go back to the crate before the turn. Which way along its row does a stone slide?
5. Can a stone in one row ever change what happens in another row?
6. Which cells of the row can stop a stone: the ones to its left, or to its right? So from which end should you read?
7. You have just met an obstacle. How far can the next stone go? You have just placed a stone. How far can the next one go?
8. What single position do you need to remember? Show `one-walk`, then step through it.
9. A stone lands at some column of its row. Which row and column of the turned crate is that?

## Traps

- **Stones passing obstacles.** Ask what an obstacle does to the next stone's furthest column. Let them run `obstacle-trap`.
- **Stones landing on each other.** Ask where the next stone should go after one lands. Let them run `stone-pile`.
- **Reading the row from the left.** Ask whether they have met the obstacle yet when they place the stone. Let them run `past-obstacle`, then `obstacle-trap`.
- **Turning the wrong way.** Ask which end of the row becomes the floor. Let them run `example-1`.

## Prerequisites

- Two-dimensional arrays and index arithmetic.
- Seeing a quarter turn as a change of rows and columns.
