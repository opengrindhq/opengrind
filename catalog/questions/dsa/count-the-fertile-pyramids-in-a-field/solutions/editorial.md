## Grow a pyramid from every cell

One cell can start several pyramids, of different heights, and they overlap. So we need a way to count each one exactly once.

Every pyramid has one apex. Take each fertile cell as the apex and grow down from it, one row at a time. Stop when the next row holds a barren cell or leaves the plot. No taller pyramid can fit, because it would hold that row too.

If `h` rows fit, heights 2, 3, up to `h` all fit. That is `h - 1` pyramids. The single cell doesn't count, because a pyramid needs two rows.

Growing upward from the same cell counts the inverse pyramids. The picture below does both on the first example, where every cell is fertile.

<figure data-figure="every-apex"></figure>

It is correct, because every cell gets its turn. But neighbouring apexes read the same ground again and again. A pyramid of height `h` has `h²` cells, and `h` can be close to the shorter side of the plot. That is O(m · n · min(m, n)²) time and O(1) space. On a full 316 by 316 plot it takes hundreds of millions of reads.

## Build each height from the three below

Call the **height** of a cell the number of rows in the tallest pyramid with its apex there. Suppose we already know the heights in the row below. Can we get this cell's height without growing anything?

Three cells touch it from below: down and left, straight down, and down and right. The picture below shows how they decide one cell of the last example.

<figure data-figure="three-below"></figure>

So every cell gets its height from a short rule:

- A barren cell gets 0.
- A fertile cell gets one more than the smallest of the three heights below it. A cell outside the plot counts as 0.

Each fertile cell then adds its height minus 1 to the count.

The rule reads only the row below, so go from the bottom row up. Inverse pyramids are the same shape upside down, so a second walk goes from the top row down. Watch the three blue cells: the smallest of them decides the purple one.

<figure data-figure="walk"></figure>

The first walk counts 7 pyramids. The second adds 5 inverse pyramids, so the answer is 12. Building answers from smaller answers already worked out is called dynamic programming.

### Why the smallest is right

Call the smallest of the three heights `s`.

Height `s + 1` always fits. Pyramids of height `s` stand at all three cells below. Together they cover every row of the bigger pyramid except its apex, and the apex is fertile.

Height `s + 2` never fits. It would hold a pyramid of height `s + 1` at each of the three cells, and one of them doesn't have that.

### The trap

It is tempting to look only at the cell straight down. Take this plot, from the test `straight-below-trap`:

```
0 1 0
0 1 1
1 1 1
```

The top cell has a fertile cell straight below it, so that rule starts a pyramid there. But the cell down and left is barren. The rule returns 8 for this plot, and the right answer is 1.

### The cost

Each walk visits every cell once and reads three heights for it. That is O(m · n) time. Only the current row of heights and the one before it are kept, so the space is O(n).
