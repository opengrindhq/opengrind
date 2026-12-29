## Check every position

A day's length is easy: `end - start`. The hard part is what earlier days already painted. That may be many separate pieces, in any order.

The simplest way is to remember every painted position in a set. Each day looks at the positions in its range one by one. A position not in the set is new: count it and add it.

The picture below runs the fourth example. Compare the orange boxes with the green ones.

<figure data-figure="every-position"></figure>

The counts are right, because the set always holds what earlier days painted. But the four days check 14 positions and only 7 are ever new. The other checks read paint that was already there.

It gets much worse. One range can be a billion long, and there can be 100,000 days. The time is O(L), where L is the sum of all the range lengths. The set takes O(P) space, for P painted positions. We need fewer things to look at, and a way not to look at them twice.

## Skip painted cells

### Fewer things to look at

Inside a stretch where no range starts or ends, every position is painted on the same days. So we can treat the whole stretch as one cell.

<figure data-figure="cuts"></figure>

Collect every `start` and `end`, sort them and drop repeats. Each pair of neighbors makes one cell, and its length is their difference. With n days there are at most 2n − 1 cells, however long the line is. This is called coordinate compression.

A cell has to add its length, not 1. Cell 2 above holds two positions.

### Never stop at a painted cell twice

Cells alone are not enough. If every day covers the same 100,000 cells, reading them all each day is still too slow.

A painted cell stays painted. So once a cell is painted, nobody needs to stop at it again. Give each cell a link:

- A free cell links to itself.
- A painted cell links to the cell after it.

Follow the links from any cell, and you stop at the first free cell from there on. Each day starts at its first cell, follows the links, paints the free cell it reaches, and repeats from the cell after. It stops when the links lead to the end of its range or past it.

In the picture below, watch day 2. After cell 0 it jumps straight to cell 3. Then day 3 finds its whole range painted without painting or counting anything.

<figure data-figure="jump-painted"></figure>

Following links could be slow if they formed a long chain. So each walk shortens the links it uses: it points a cell at its link's link. This structure, with links that lead to one shared place and get shorter as they are used, is **union-find**, and the shortening is path compression.

### Why the counts are right

Links only ever jump over painted cells, so no free cell in the range is missed. A cell is linked onward the moment it is counted, so it is never counted again. Together, each cell's length goes to the first day that covers it.

A tempting shortcut is to compare each day only with the day before. On `[[0, 10], [20, 30], [5, 25]]` it gives day 2 a count of 15. The right count is 10, because day 0 had already painted 5 to 10.

### Cost

Sorting the ends takes O(n log n) time. A cell is painted at most once, so all days together paint at most 2n − 1 cells. Each paint, and each day's start, follows links once. With path compression those walks take O(n log n) in total at worst, and are very short in practice. So the time is O(n log n).

The ends, the links and the answer take O(n) space.
