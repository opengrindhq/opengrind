## Flood from the start

A piece shows you where its own street goes. It doesn't tell you whether the next cell's street meets it.

So start with the simplest walk and see where it breaks. Stand on a cell, look at its two open sides, and step through either one. The picture below does this on a row of four pieces.

<figure data-figure="one-sided"></figure>

The walk reaches the last cell and answers `true`. But that corner opens up and right. The street from the left runs into its closed side. The answer is `false`.

### Both pieces have to agree

An edge between two cells is open only when both streets reach it. So each step needs two checks. The piece we stand on must open toward the next cell. The next piece must open back, on the opposite side.

Here is the same row with both checks.

<figure data-figure="both-sides"></figure>

### Walk every street that leaves the start

Two streets can leave the start, and one may be a dead end. So we keep a pile of waiting cells. Each step takes the newest one, looks at its open sides, and adds every new cell it can step to.

We mark a cell when we add it, and never add a marked cell again. Without the marks, two joined cells would send us back and forth forever.

The picture below shows this on a larger grid. Watch the third step: the first street stops, and the walk goes back to the cell that was waiting.

<figure data-figure="walk"></figure>

Taking the newest waiting cell first is called depth-first search. A queue, which takes the oldest first, gives the same answer. We only ask whether the end can be reached, not how fast.

### Why the answer is right

Every step passes both checks, so a marked cell can really be reached. That makes `true` safe.

For `false`, the pile is empty. Every marked cell has had its open sides tried. So no open edge leads from a marked cell to an unmarked one, and the end is truly cut off.

Stepping only right and down is not enough. In the picture, the only way through goes up once, from row 2 to row 1. A walk that never goes up answers `false` there.

### In the code

Each side gets its own bit: 1 for up, 2 for down, 4 for left, 8 for right. `OPEN` holds the sum of the two sides each piece opens. Piece 1 opens left and right, so its entry is 4 + 8 = 12. One `&` then tells us whether a side is open. `OPP` gives the opposite side, for the check on the next piece.

### Cost

Each cell is added at most once, and we look at four sides of it. That is O(m × n) time. The marks take O(m × n) space.

The pile stays tiny. A piece has two open sides, and past the start one of them is where we came from. So each cell adds at most one more, and the pile never holds more than two.

Writing the walk as a recursive function is risky. One street can wind through all 90,000 cells, which means 90,000 calls inside each other. Many languages run out of call stack before that.
