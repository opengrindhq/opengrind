## Open cells from a queue

One click may change one cell or almost the whole board. The hard part is knowing where the reveal stops.

You could sweep the board again and again, opening every `E` that touches a blank from this click, until a sweep changes nothing. Each sweep reads every cell, and a winding board needs many sweeps. We want to look only where the reveal can go next.

So take one empty cell and count the mines around it. The count decides everything. The picture below opens two cells of the fourth example's board, each on its own.

<figure data-figure="rule"></figure>

A blank has no mine around it, so every cell around it is safe to open. That is why the reveal goes on. A digit says a mine is next to it, so the reveal stops there.

Now do this for one cell after another. Keep a queue, a line where cells join at the back and leave from the front. It starts with the clicked cell. Take the front cell off and count the mines around it:

- At least one mine: write the digit. Nothing joins the queue.
- No mine: write `B`. Every `E` around it joins the back.

Two blanks can touch the same cell, so it can join the queue twice. When a cell comes off and is no longer `E`, skip it.

The picture below runs this on the same board. Watch the queue: it grows only when a cell turns into `B`.

<figure data-figure="spread"></figure>

Opening cells outward from a start like this is called a flood fill. With a queue, it is a breadth-first search.

A clicked mine is handled before any of this. It becomes `X`, and the board is returned.

### Why it's correct

Every `E` around a blank joins the queue, so no cell the rules reveal is missed. Cells join only from a blank, so nothing else is opened. The order doesn't matter either: a cell's digit depends only on the mines, and those never move.

### The corners count

A common slip is to look only above, below, left and right. The picture below makes that mistake on the same board. Watch the top middle cell, which touches the mine only at a corner.

<figure data-figure="sides-only"></figure>

One missed corner does two kinds of harm. The cell shows a blank where it should show a digit, and the reveal runs on through it. Test `diagonal-only-mine` catches the same slip.

### Why not recursion

A recursive version is shorter: opening a blank calls itself on each cell around it. But the calls can nest one deeper for every blank in a chain. On test `open-field`, a 50 by 50 board with one mine, that passes Python's default limit of 1,000. The tests here raise that limit, but a real program may not. The queue has no such limit.

### Cost

Say the board has m rows and n columns. Each cell is opened at most once, and opening it looks at up to eight cells. A blank adds at most eight cells to the queue, so at most 8 × m × n join in all. The time is O(m·n), and the queue takes O(m·n) space.

The skip matters for this. Without it, a cell is opened again each time it comes off, and adds its neighbours again. On `open-field` that runs far past the time limit.
