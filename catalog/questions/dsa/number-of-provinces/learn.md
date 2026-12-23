## Pattern

Visit everything you can reach from a start, then move on to a start you have not visited. Count the starts.

## Key insight

No link leaves a province. So a walk from one of its cities reaches all of it and nothing else. Mark what each walk reaches, and every province is started exactly once. Counting starts counts provinces.

## Questions that lead there

1. Show `question`. Which cities does row 0 name? Is that the whole province of city 0?
2. Suppose every city has a label, and linked cities keep the smaller of their two. When is it safe to stop? Show `spread`, then step through it.
3. In `spread`, why does city 3 need a second sweep? How many sweeps could a chain of 200 cities need?
4. Instead of waiting for labels, start at city 0 and follow links. Which cities can you reach, and which can you never reach?
5. Once that province is marked, where do you start next? Show `scan`, then step through it.
6. In `scan`, why does the count stay the same at cities 3 to 6?
7. How do you make sure a walk reaches the whole province and still ends? Show `walk`, then step through it.
8. In `walk`, which row brings city 3 in? What does an empty stack tell you?
9. How many times is each row of the matrix read?

## Traps

- **Distinct rows.** Ask whether the ends of a chain have the same row as the middle. Let them run `chain-of-three`.
- **Marking only direct links.** Ask whether a city reached through another city belongs to the province. Let them run `loop-of-five`.
- **Counting links.** Ask what a link adds when its two cities are already linked through a third. Let them run `full-triangle`.

## Prerequisites

- Reading a matrix by row and column.
- A stack: the last item put on comes off first.
- Keeping a record of what has been visited.
