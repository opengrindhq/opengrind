## Pattern

Breadth-first search from many starts at once, after a first walk that collects those starts.

## Key insight

Every cell of the first island costs nothing to stand on, so all of them start in the same queue with count 0. Cells leave the queue in order of water changed. So the first step onto the other island ends the shortest bridge.

## Questions that lead there

1. Show `question`. Which water cells join the islands? Could one cell do it?
2. How would you tell the two islands apart? Show `collect`, then step through it.
3. A bridge leaves the first island from one of its cells. If you try each cell as the start, how do you count the water changed?
4. Show `each-start`, then step through it. Which start gives the smallest count, and could you have known that in advance?
5. What does each new search do again?
6. What does it cost to stand on any cell of the first island? So which cells could start with count 0, all together?
7. When a cell comes off the queue, what count does the unreached water beside it get? Show `spread`, then step through it.
8. Look at the colours in the queue at any step. Why is the first step onto the other island the shortest bridge?
9. At that step, which cell's count do you return?

## Traps

- **Starting from one cell only.** Ask whether the bridge has to leave from the first cell found. Let them run `first-cell-trap`.
- **Measuring between the first cells.** Ask whether the first land cell of each island is always the closest pair. Let them run `left-edge-pair`.
- **Counting the landing cell.** Ask whether the cell they step onto has to change. Let them run `tiny-diagonal`.
- **Taking the first island for the other one.** Ask what happens when the search steps onto land of the island it left. Let them run `two-by-two-blocks`.

## Prerequisites

- Reading a grid as cells with four neighbours.
- A queue: cells join at the back and leave from the front.
- Collecting one connected group of cells.
