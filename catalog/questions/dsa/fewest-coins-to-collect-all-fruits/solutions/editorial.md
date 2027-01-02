## Dynamic programming from the back, scanning each reach

A fruit you already have for free may still be worth buying, because buying it brings more fruits. So at every fruit there is a choice, and trying every set of purchases takes far too long.

Say we have just bought fruit `f`. What can we buy next? Fruits `f + 1` to `2 * f` came free, and any of them could be bought anyway. Fruit `2 * f + 1` didn't come free. Unless one of those brings it, we have to buy it. So **the next purchase is never later than fruit `2 * f + 1`**. Call that the reach of fruit `f`. If the reach goes past the last fruit, we may also stop.

Every next purchase has a higher number. So fill a box for each fruit, starting from the last. Box `f` holds the fewest coins to own fruit `f` and everything after it, if fruit `f` is bought. That is its price plus the smallest box in reach.

One extra box stands past the last fruit. It holds 0, because nothing is left to buy.

In the picture below, watch the brace. It covers the boxes that could come next.

<figure data-figure="scan"></figure>

The boxes hold whole costs, not prices, because a fruit that is cheap to buy can still leave a lot to pay for. On `prices = [1, 2, 3, 4, 5, 6, 7, 8]`, always taking the lowest price in reach gives 10, but the answer is 7.

### Why nothing is missed

Every way to own all the fruits is a chain of purchases with rising numbers. It starts at fruit 1, which nothing else can free, and no step goes past the reach. The scan looks at every possible next step, and each box it reads is already final. This is dynamic programming: small answers are stored and reused for bigger ones.

The last fruit in reach is easy to lose. Stopping the scan at `2 * f` gives 10 on `prices = [2, 8, 2]`, where the answer is 4.

### Cost

Each fruit scans up to `n` boxes, so this is O(n²) time. The boxes take O(n) space. With 1,000 fruits that is fast enough, but neighbouring fruits read many of the same boxes again.

## Dynamic programming from the back with a sliding window minimum

Going from fruit `f` to fruit `f - 1`, one new box comes into reach on the left, and up to two fall out on the right. We only need the smallest box in reach, without scanning for it.

**A box can be forgotten once a nearer one costs no more.** Any later step that reaches the far one reaches the near one too, so the far one is never needed again.

So keep a line of the purchases that can still win. Before filling box `f`:

1. Fruit `f + 1` joins at the back. First, drop every fruit at the back that costs the same or more.
2. Drop the front while it is past the reach of `f`.

Now costs rise from front to back, so the front is the smallest box in reach. Box `f` is its price plus the front's cost.

The picture below fills the same boxes. Watch the line under them: numbers leave from both ends, and only the front fills a box.

<figure data-figure="line"></figure>

A list that adds and removes at both ends is a deque. Used this way, to read the smallest value in a moving range, it gives a sliding window minimum.

### Why dropping is safe

A fruit dropped from the back has a nearer one that costs no more, and that one stays in reach longer. A fruit dropped from the front is past the reach of `f`, and every fruit still to fill reaches less far. Neither can ever be the best next purchase again.

Jumping straight to the first fruit that isn't free looks tempting, but it skips the cheaper choices on the way. On `prices = [5, 1, 100, 100]` it pays 105. Buying fruit 2 for 1 coin frees the other two, so the answer is 6.

### Cost

Each number joins the line once and leaves at most once. So all the drops together take O(n) steps, and the whole run is O(n) time. The boxes and the line take O(n) space.
