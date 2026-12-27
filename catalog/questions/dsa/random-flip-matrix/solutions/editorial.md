## Draw until the cell is still 0

Picking a random cell is easy. The hard part is picking only from the cells still 0, when flips keep taking cells out of that group.

The simplest way is to draw any row and column, then look at the cell. If it is already 1, throw the draw away and draw again. This is called **rejection sampling**.

A hash set remembers the cells that are 1. We don't build the grid itself, because it can have 100 million cells.

The picture below flips every cell of a 3 by 2 grid. Watch the number of draws under it.

<figure data-figure="draw-again"></figure>

It is fair. Every draw treats the cells still 0 alike, and throwing away the others doesn't change that.

### Cost

If `z` of the `C` cells are still 0, a flip needs `C / z` draws on average. On an empty grid that is one. For the last cell of a 1,000-cell grid it is 1,000, and there is no upper limit. The set takes O(k) space after `k` flips.

## Draw from the free count, and remap the used index

A draw is wasted only when it can land on a 1. So keep a list of the cells still 0, and draw a slot in that list. Then one draw is always enough.

First give each cell a number: `cell = row × n + column`. The list starts as every number in order. The picture below takes one cell out of it.

<figure data-figure="gap"></figure>

The list stays in one unbroken piece, one slot shorter. This is known as **swap and remove**.

But a real list of 100 million numbers is slow to build. We don't need it, because almost every slot still holds its own number. Keep only two things:

- `free`, how many slots are left;
- `moved`, a hash map from a slot to the cell moved into it. A slot that isn't in the map stands for the cell with its own number.

A flip draws a slot below `free` and looks up its cell. Then it lowers `free` by one and moves the last slot's cell into the drawn slot. Watch slot 3 below: it is drawn twice and gives two different cells.

<figure data-figure="flips"></figure>

To return a position, turn the number back. The row is `cell / n`, rounded down, and the column is the remainder.

`reset` sets `free` back to `m × n` and empties the map. Every slot then stands for its own cell again.

### Why it's fair

After every flip, slots 0 to `free - 1` stand for exactly the cells still 0, each once. The drawn cell leaves, the last one takes its slot, and no other slot changes. So one draw over those slots gives each cell the same chance.

### Two traps

**Leaving the drawn slot as it was.** The range shrinks, but the slot still gives its old cell. The picture below makes the same draws with that mistake. The test `big-thin-strip` catches it.

<figure data-figure="old-cell"></figure>

**Moving the last slot's number, not its cell.** The last slot may itself hold a moved cell. In the run above, the third flip drops slot 3, which stands for cell 4. Writing 3 into slot 0 would bring back a cell that is already 1. So look the last slot up in the map too.

### Cost

A flip is one draw, two lookups and one write, so it takes O(1) time on average. The map gains at most one entry per flip, so it takes O(k) space for `k` flips since the last reset. The size of the grid doesn't matter.

`reset` is O(1) when it starts a new map. Clearing the old map in place takes O(k), and each entry is cleared only once.
