## Walk from every start

Choosing a start fixes the whole walk, because you can't stop early. A magician who gives a lot now may lead straight to one who takes more. So no start can be judged by its first stop.

The simplest way is to try them all. For each start, add up every `k`-th magician until the line ends, and keep the largest total.

The picture below does this on the first example, where `k` is 2. Each step writes one walk as a row. Watch the orange numbers: an earlier walk already added them.

<figure data-figure="every-walk"></figure>

This is correct, because every start is tried. But the first two rows visit every magician between them. The other six rows only repeat those numbers.

A walk can have about `n / k` stops, and there are `n` starts, so the time is O(n² / k). With 100,000 magicians and `k = 1`, that is about 5 billion additions. The space is O(1).

## Suffix sums with a stride

Look at the row from magician 0 again. After its first stop, it is exactly the walk from magician 2. So the total from any magician is their own energy plus the total from the magician `k` places ahead.

Give each magician a box, `totals[i]`, for the total of the walk that starts there:

`totals[i] = energy[i] + totals[i + k]`

Box `i` needs a box further right, so fill the boxes from the far end back to the start. The last `k` magicians have nobody `k` places ahead. Their boxes hold just their own energy.

Step through the picture below. Before each step, find the box the arrow will come from. The lower grid shows the same walks as before. Each one now adds a single new number, in purple, and gets the orange ones already summed.

<figure data-figure="fill"></figure>

The answer is the largest box. A total from some position to the end is called a suffix sum. Here the sum moves `k` places at a time, and that step size is called a stride.

### Why it's correct

Every walk that starts at `i` must go on to `i + k`, if that magician exists. From there it makes the same stops as the walk from `i + k`. That box is already final, because it lies to the right. So every box is exact, and the largest covers every possible start.

### The trap: a best that starts at zero

Every walk includes at least one magician, so the best total can be negative. If `best` starts at 0, a line where every walk loses energy gives 0, which no walk collects. The picture below runs that mistake.

<figure data-figure="zero-floor"></figure>

Start `best` from a real box instead, such as `totals[0]`, or take the maximum of the boxes.

### Cost

Each box takes one addition, and finding the largest takes one more pass. That is O(n) time. The boxes take O(n) space. A total is at most 100 million in size, so a 32-bit integer is enough.
