## List every path of the word's length, then compare

The first letter may appear on several cells. From each one the path can turn up, down, left or right, and we can't tell which way leads to the whole word.

The simplest way is to try them all. From every cell, build every path that has as many cells as the word and uses no cell twice. Then compare its letters with the word.

The picture below does this on a small board with the word AAB. Each step finishes one path. Watch the second letter: two of the paths are already wrong there, but they are finished anyway.

<figure data-figure="whole-paths"></figure>

It is correct, because no path is skipped. But each new cell has up to three sides to go to. A word of 15 letters can make almost 5 million paths from one start, and a 6 × 6 board has 36 starts. Time is O(m × n × 3^L) for a word of L letters. Space is O(L), for the path being built.

## Depth-first search with marks that are undone

A path with a wrong second letter stays wrong, whatever comes after it. So check each letter before stepping on its cell. One wrong letter then rules out every longer path through that cell.

Start at each cell in turn. If it holds the first letter, look at its four sides for the second letter, and so on. Going as far as one path allows before trying another is called depth-first search.

Two things can stop a path: a wrong letter, or a cell the path already uses. Marking each cell while the path is on it catches the second. The code writes `#` over the letter, and `#` fits no letter of any word.

When all four sides of a cell fail, the path steps back. It first puts the letter back, so the cell is free for other paths. Undoing a choice on the way back is called backtracking.

The picture below runs this on the same board. Each step looks at one cell. Sides that are off the board fail at once, so they have no step. Watch the two cells in the top row. The first path uses them and gets stuck. Then the second path uses the same two cells the other way round, and finds the word.

<figure data-figure="walk"></figure>

### Why the cells must be freed

The picture below runs the same search with one line missing: it never frees a cell. The first dead end leaves both top cells marked, so the start that works is refused.

<figure data-figure="never-freed"></figure>

A mark means "on the path now", not "seen before". A cell that failed as the second letter can still be right as the first.

### Why nothing is missed

Every cell is tried as a start, and every side is tried from each cell on the path. A side is dropped only when its letter is wrong or the path already uses it. No valid path could go there. So if the word is on the board, the search reaches it.

Leaving out the marks breaks it the other way. On the board A B over C D, the word ABA would step back onto the first A and return true. The answer is false.

### Cost

In the worst case, such as a board full of one letter, few paths stop early. Each cell tries four sides, so time is at most O(m × n × 4^L). On most boards a wrong letter ends a path after a step or two.

Space is O(L). The recursion is never deeper than the word, and the marks live on the board itself.
