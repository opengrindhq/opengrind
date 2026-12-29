## Work out every building

A limit seems to be about one building. In fact it holds down the whole row. If building 9 may be at most 1, building 8 may be at most 2, and building 7 at most 3. A limit far away can be the one that decides a height.

So ask each limit what it allows. Walking away from a limited building, the row climbs by at most 1 at each step. That allows any other building the limit plus the distance. Building 1 is fixed at 0, so treat it as one more limit.

A building must obey every limit, so its height is the smallest of the amounts allowed. The picture below does this for each building of the fourth example. Watch which row of the table holds the smallest number.

<figure data-figure="every-building"></figure>

These heights really make a valid row. One step along the row, each amount changes by exactly 1. So the smallest of them changes by at most 1. No building can be taller, so the tallest one is the answer.

With `m` limits, this takes O(n · m) time and O(m) space. A row can have a billion buildings, so even one look at each is too slow.

## Lower each limit from both sides, then check each gap

Look at the table again. Between two limited buildings nothing new happens: the row climbs from one and comes down to the other. So we can work with the limited buildings alone, and skip all the rest.

First, the limits themselves need care. A building's limit may be 6 when the limits around it allow only 3. Call the most a limited building can really be its cap. Each cap starts at the building's limit, and we lower it until it is true.

Sort the limited buildings by number, with building 1 first. Then walk from left to right. A cap can be no more than the cap before it plus the steps between them.

<figure data-figure="from-left"></figure>

That walk never checks a cap against the ones to its right. The cap of 5 on building 7 can be reached from the left, but the row can't get back down to 1 by building 9. So walk back, and check each cap against the one after it.

<figure data-figure="from-right"></figure>

Now neighboring caps never differ by more than the steps between them. The row can touch every one of them.

What is left is the highest point in each gap. One slope climbs from the cap on the left, the other from the cap on the right. One step to the right, the first goes up by 1 and the second goes down by 1. So their sum is the same at every building in the gap: `left_cap + right_cap + gap`. The lower slope is the one the row must obey, and it is at most half that sum, rounded down. The row gets that high where the slopes meet.

<figure data-figure="gaps"></figure>

After the last cap nothing is limited. The row climbs to building `n`, which adds `n - ids[-1]`.

### Why two walks are enough

The second walk lowers caps, so could it undo the first? It lowers a cap only to the next cap plus the steps between. The next cap is then below this one, so the first walk's rule still holds for that pair.

Limits further away count too. Each cap already carries what the caps beyond it allow.

### The trap: only one walk

Take 6 buildings, with building 5 limited to 10 and building 6 limited to 0. The walk from the left lowers the 10 to 4, and that looks right. The picture below goes straight on to the gaps.

<figure data-figure="left-only"></figure>

### Cost

Sorting `m` limits takes O(m log m) time. The two walks and the check of the gaps each take O(m). The buildings between the limits are never visited, so `n` doesn't matter. The sorted numbers and caps take O(m) space.
