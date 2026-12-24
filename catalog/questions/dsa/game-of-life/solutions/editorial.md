## Read from a copy

The rules are simple. The hard part is that all cells change at the same moment, while code changes them one at a time.

The first idea is to visit the cells in order. Count the live cells around each one, and write its next state into the board at once. The picture below runs that on the fourth example.

Watch the centre. It has four live neighbours, so it dies and is written 0. The next cell, on its right, should count three live neighbours and come alive. But it now reads a 0 in the centre, counts two, and stays dead. A cell in the bottom row goes wrong in the same way.

<figure data-figure="change-at-once"></figure>

So every count must read the board as given. The simplest way is to copy the board before changing anything. The code calls the copy `old`. Counts read only `old`, and results are written only to `board`.

The picture below runs this on the same board. Look at the cell to the right of the centre again. In `board` the centre has already died, but `old` still shows it live. The count is three, and the cell comes alive.

<figure data-figure="from-copy"></figure>

The order of the visits no longer matters, because nothing a count reads is ever written.

A cell at the edge has fewer neighbours. So the block of cells around it is cut off at the edge, which is what `top`, `bottom`, `left` and `right` are for. Take care with the rules too. A live cell with three live neighbours survives, which the `three-neighbours-trap` test checks. A dead cell with four or more stays dead, which the `crowded-dead-trap` test checks.

Each of the `m × n` cells looks at no more than eight others, so the time is O(mn). The copy holds `m × n` numbers, so the extra space is O(mn).

## Next state in a spare bit

The copy is there only to remember the old states. But the board has room for them. A cell holds just 0 or 1, which takes one bit, a single binary digit. An integer has many more.

So let one number hold both states. The first bit, the lowest one, keeps the old state. The second bit holds the next state, and setting it adds 2:

| Number | Old state | Next state |
|---|---|---|
| 0 | dead | dead |
| 1 | live | dead |
| 2 | dead | live |
| 3 | live | live |

Counts read only the first bit, with `& 1`. That reads 2 as 0, and 3 as 1. Setting the second bit never touches the first, so every count still sees the board as given. This is the copy's guarantee, without the copy.

The picture below runs this first pass. Watch the last cell. Both a 2 above it and a 2 to its left count as dead, because those cells were dead when the board was given.

<figure data-figure="both-states"></figure>

Once every cell is done, the old states are no longer needed. A second pass shifts each number right by one bit, written `>>= 1`. The old state drops off, and the next state takes its place.

<figure data-figure="drop-old"></figure>

The shift must wait for a pass of its own. Shifting a cell during the first pass would wipe out its old state before its later neighbours had counted it. That is the first mistake again. Leaving the shift out is a mistake too: the board would still hold 2s and 3s.

The first pass looks at no more than eight neighbours for each cell, and the second visits each cell once. That is O(mn) time. Nothing is stored outside the board but a few numbers, so the extra space is O(1).
