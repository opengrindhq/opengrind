## Rectangle graph and topological order

The finished grid shows only what was left on top. A colour may show in two far corners because other layers hid the rest of it. We have to work out what lies underneath, and in what order it was printed.

Trying every order is hopeless. With 60 colours, the number of orders has 82 digits. But each colour tells us something about the order.

Take one colour. It has one layer, and that layer is a solid rectangle. So it covered at least the smallest rectangle that holds all its cells. If another colour shows inside that rectangle, it was printed later, on top.

Draw that as an arrow, from the colour printed first to the colour printed later. The picture below does this for the fourth example, one colour at each step. Watch colour 4: it shows in only two cells, but its layer was the whole grid.

<figure data-figure="arrows"></figure>

Now we need an order that respects every arrow. For each colour, count the colours it still waits for, which is the number of arrows into it. A colour with a count of zero is free, so print it. Every colour it has an arrow to then waits for one fewer.

The next picture prints the same grid this way. Watch the empty grid on the right turn into the finished one.

<figure data-figure="print"></figure>

This order is called a topological sort: every arrow points from an earlier colour to a later one.

### Why it works

Say every colour gets printed, each over its smallest rectangle. Look at any cell. Every other colour whose rectangle covers it has an arrow to the colour that should show there. So the right colour is printed last on that cell, and it stays.

A larger rectangle never helps. It covers the same cells and more, so it can only add arrows.

Now say some colours never become free. Each of them waits for another one that is also left. Follow those waits and you must come back to a colour you have already met, because there are only so many colours. That is a loop, and no order can start it. Two colours are enough:

<figure data-figure="stuck"></figure>

A loop can be longer. Four colours can each cover part of the next, round in a ring, with no two of them waiting for each other directly. So checking pairs isn't enough; the printing itself has to show that nobody is stuck.

The answer is `true` exactly when the number of printed colours equals the number of colours in the grid.

### The trap

It is tempting to read only the outline of each rectangle. A colour can sit in the middle and never touch that outline. In the picture below, a ring of 2 lies inside a ring of 1, with one more 1 at the centre.

<figure data-figure="outline"></figure>

The outlines give no arrows, so the shortcut says `true`. Reading every cell of each rectangle finds both arrows, and they form a loop.

### Cost

Let `C` be the number of colours, in a grid of `m` rows and `n` columns. Each rectangle has at most `m × n` cells and we read each one once, so finding the arrows takes O(C × m × n) time. For the largest grid that is 60 × 3,600 = 216,000 cells. There are at most C² arrows, and each is used once. A new colour needs a cell of its own, so C² is never more than C × m × n.

The arrows take O(C²) space.
