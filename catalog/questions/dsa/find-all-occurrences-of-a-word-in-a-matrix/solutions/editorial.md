## Follow every path from each start

The first letter may stand in many cells, and from each of them a path can turn eight ways. You can't tell which way spells the word until you look.

The plain way is to build every path of the right length, then compare its letters with the word. The word has at most eight letters, so a path takes at most seven steps. With up to eight ways each time, that is as many as two million paths from one start. Most of them go wrong at the second letter and are finished anyway.

So check each letter before stepping on its cell. A path with a wrong letter stays wrong, whatever comes after it, so one check rules out every longer path through that cell.

Take each cell that holds the first letter as a start. Mark it as used, then look at the eight cells around it. Step on each one that is inside the grid, holds the letter wanted, and isn't used. Do the same from there. A path that places the last letter counts as 1.

When a cell has nothing left to try, free it and step back to the cell before. The number of paths from a cell is the sum over the cells it could step to.

The picture below follows one start with the word ABC. Watch the C: both paths end on it, and each counts.

<figure data-figure="one-start"></figure>

Going as far as one path allows before trying the next is called depth-first search. Undoing a step on the way back is called backtracking.

### Why a cell must be marked

The picture below leaves the marks out, on the test `revisit-trap`.

<figure data-figure="forgets"></figure>

### Why a cell must be freed

A mark means "on this path now", not "seen before". The picture below runs example 2, where four starts share the middle cell.

<figure data-figure="every-start"></figure>

Without the freeing, every cell a path stepped on would stay marked, the middle one too. Later paths could not use those cells, and the answer would be 7 instead of 20.

### Why the count is right

Every cell with the first letter is tried as a start, and every cell around the path's last cell is tried next. One is refused only when it is off the grid, holds a wrong letter, or is already on this path. No allowed path could go there, so none is missed.

None is counted twice either. Two different ways through the search differ at some step, so they are different paths.

Three slips break this:

- Stopping at the first path from a start gives 1 on `dead-end-branches`, where the answer is 2.
- Leaving out the diagonals gives 0 on `diagonal-trap`, where the answer is 1.
- Wrapping from the last column round to the first gives 1 on `wrap-row`, where the answer is 0.

A word of one letter needs no steps, so every cell that holds it counts as one path.

### Cost

Each step has at most eight ways on. For a word of L letters, time is at most O(rows × cols × 8^L).

Checking letters early helps when the letters vary. On a grid of one repeated letter it saves nothing, because every path fits. We still have to count them one at a time.

Space is O(rows × cols) for the marks, plus O(L) for the calls, which go no deeper than the word.
