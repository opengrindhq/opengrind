## Ask every cell

The diamond is easy to see and awkward to write. Every line has its own number of spaces and its own number of digits, and both must be right.

One way needs no counting of either. Start with a blank square of `2n - 1` by `2n - 1` cells. Then ask each cell one question: are you inside the diamond?

A cell has two distances, one to the middle row and one to the middle column. On the middle row, the diamond reaches `n - 1` columns to each side. Each row further away, it reaches one column less. So a cell is inside when its two distances add up to at most `n - 1`.

An inside cell then needs its digit. Its row starts with as many spaces as its row distance. Take that away from the column to get the position `p`, and write `p % 9 + 1`.

The picture below asks all nine cells for `n = 2`. Watch the sums on the left make the shape on the right.

<figure data-figure="ask-every-cell"></figure>

The crossed-out cells are spaces after the digits. The answer must not have them, so a last pass trims every line. Forget it, and `example-1` already fails: its top line comes out as two spaces, a 1 and two more spaces.

**Cost.** The square has `(2n - 1)²` cells, so the time and the space are O(n²). That is fast enough here. But it asks the same question again and again along a row, and it fills cells only to trim them.

## Build each line from its distance

Every cell in a row has the same distance to the middle row. So work with that distance once per line, not once per cell.

Look at the middle line. It is a middle digit with `n - 1` digits on each side. One line up or down, the line loses one cell at each end. Two lines away, it loses two at each end. So one number, the distance to the middle line, gives everything:

- The cells lost on the left become spaces, so `pad` is the distance.
- Each side of the middle digit keeps `half = n - 1 - pad` digits.
- The line has `half + 1 + half` digits.
- The cells lost on the right are simply never written, so there is nothing to trim.

The picture below builds the lines for `n = 3`. Watch the small grid: as the spaces go up by one, the digits go down by two.

<figure data-figure="line-by-line"></figure>

**Why it is correct.** Spaces plus the left half always make `pad + half = n - 1` cells. So the middle digit of every line stands in column `n - 1`, and the lines are centred. The distance has no direction, so the lower half mirrors the upper half with no second loop. The middle row has distance 0 and is built once.

**The trap: what follows 9.** The digits run through nine values, 1 to 9. Taking the count modulo 10 gives ten values, and one of them is 0. The picture below shows the end of the middle line for `n = 6`, which is the test `n-6`.

<figure data-figure="past-nine"></figure>

No line has more than 9 digits until `n = 6`, so smaller sizes hide the mistake. The cure is to count positions from 0, take the remainder by 9, and only then add 1.

**Cost.** The digits alone number `n² + (n - 1)²`, and each character is written once. So the time is O(n²), and the lines we return take O(n²) space. The answer itself is that long, so no method can grow more slowly. This one writes about three quarters of the cells the full square has.
