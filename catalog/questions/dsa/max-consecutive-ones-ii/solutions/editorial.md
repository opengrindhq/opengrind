## Extend a stretch from every start

You get one flip, and you can't tell from a zero alone how long a run it would join.

So don't choose a zero. Choose a stretch, meaning some neighbouring positions, and count its zeros. With no zeros it is already a run of ones. With one zero, flip it. With two or more, one flip can't fix it. The question becomes: what is the longest stretch with at most one zero?

The plain way tries every start. From each one, walk right and count zeros. Stop at the second zero, because every longer stretch from that start holds the same two.

The picture below walks the list `[1, 0, 1, 1, 0, 1, 1]`. The grid has a cell for every stretch: its row is the start, its column the end. Watch row 0. The walk stops at position 4, and the rest of the row is crossed out.

<figure data-figure="every-start"></figure>

It is correct, because the best stretch has to start somewhere. But each walk can run to the end of the list, so the time is O(n²). On 100,000 ones that is about 5 billion steps. The space is O(1).

The lower rows show the waste. The walks from 3 onward only pass boxes that the walk from 2 has already counted.

## Keep a window with at most one zero

When a second zero turns up, most of the stretch may still be good. Only the older zero, and what comes before it, has to go.

So keep a window from `left` to `right`, and count the zeros in it. Move `right` one box at a time. While the count is 2, move `left` forward, and lower the count when it passes a zero. This is a sliding window.

The picture below uses the same grid, but now each step settles a whole column: every stretch that ends at `right`. Watch what happens at position 4. `left` passes a one and then the older zero, and a whole block of stretches is crossed out at once.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` moves past a start only when the stretch from there to `right` holds two zeros. Adding more boxes never removes a zero, so that start can never fit again.

`left` stops as soon as one zero remains. So the window is the longest stretch that fits and ends at `right`. The best stretch ends somewhere, and we measure the window at every end.

### The trap: starting again at the second zero

It is tempting to start a fresh window at the zero that broke the old one. The ones between the two zeros are then lost. The picture below shows it on `[0, 1, 1, 0, 1, 1, 1]`.

<figure data-figure="restart"></figure>

It returns 4. Moving `left` just past the older zero keeps those two ones, and gives the right answer, 6.

One more slip is common. Record the length only after `left` has moved. On `[1, 0, 1, 1, 0]`, recording it first counts a window with two zeros and returns 5. The answer is 4.

### Cost

There is a loop inside a loop, but both ends only move forward. Each position enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). Only a few numbers are kept, so the space is O(1).
