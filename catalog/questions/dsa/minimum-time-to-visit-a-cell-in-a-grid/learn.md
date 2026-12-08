## Pattern

A shortest-time search where the cost of a move depends on the time you arrive.

## Key insight

Time moves forward one second per step, so the earliest second you reach a cell is the thing to track. A cell that isn't open yet can't be entered, but you can spend time next to it. Every step flips the parity of the second, so a cell is only ever occupied at seconds of one parity. A closed cell is then entered at its opening second if the parity fits, and one second later if it doesn't. Settling cells in order of their earliest second gives the answer.

## Questions that lead there

1. If every cell were open, how many seconds would the trip take?
2. What happens when the next cell opens later than you could step onto it?
3. Can you spend a few seconds somewhere else and come back? What do you lose or gain?
4. Every step adds one second. Which seconds can a given cell ever be occupied at?
5. If you record the earliest second for each cell, which cell should you process first?
6. When is the answer -1, and how can you tell from the start?

## Traps

- **Ignoring the parity.** Ask: "Can the bottom-right cell be occupied at second 3 here?" Let them run `parity-trap`.
- **Waiting one extra second.** Ask: "When the parity already fits, must you wait at all?" Let them run `wait-extra-trap`.
- **Missing the stuck start.** Ask: "What if both neighbours of the start are closed at second 1?" Let them run `stuck-at-start`.

## Prerequisites

- Shortest paths with a priority queue.
- Breadth-first search on grids.
