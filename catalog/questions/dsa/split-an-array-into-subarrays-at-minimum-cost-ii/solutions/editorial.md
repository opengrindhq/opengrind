## Sort every window

Piece 1 always starts at position 0, so `nums[0]` is always paid. The hard part is choosing the other `k - 1` starts. The cheapest positions in the list may lie too far apart.

So look at the rule again. The first and the last of those starts are at most `dist` apart. The ones between them lie inside that span. All `k - 1` starts therefore fit in one window of `dist + 1` neighbouring positions.

It works the other way round too. Any two positions in such a window are at most `dist` apart, so any `k - 1` of them are allowed starts. Nothing stops us from taking the cheapest ones.

That gives a simple plan. Try every window that starts at position 1 or later, sort its costs, and add up the first `k - 1`. The picture below walks the fourth example, where `k - 1` is 2.

<figure data-figure="sort-every-window"></figure>

No allowed cut is missed. If its starts sit close to the end of the list, the last window holds them all.

There are `n - dist - 1` windows, and sorting one takes O(dist log dist) time. With 100,000 costs and a `dist` of 50,000, that is about 50,000 sorts of 50,000 costs each. It is far too slow. The sorted copy takes O(dist) space.

## Slide a window and keep its cheapest values in a Fenwick tree

Two neighbouring windows share all but one position each. When the window slides, one cost leaves and one enters. Sorting everything again repeats almost all the work.

### Give every cost a fixed place

Sort the costs after the first one, once. Each keeps its place in that order for the whole run. Equal costs take places side by side, the leftmost position first.

Now a slide only switches one place off and another on. In the picture below, blue costs are in the window. The first `k - 1` blue ones from the left are the cheapest.

<figure data-figure="slide"></figure>

### Add up the cheapest quickly

Reading the places from the left could take `n` steps for each window. So keep totals for blocks of places. Each block stores how many of its places are in the window, and what those cost together.

<figure data-figure="blocks"></figure>

Block sizes are powers of two. Each place is in at most one block of each size, so at most 17 blocks for 100,000 costs. This layout is called a **Fenwick tree**, or binary indexed tree.

To find the cheapest `k - 1`, try the biggest block first. If it holds no more window costs than we still need, take it whole and go on from its end. If it holds too many, skip it. Either way, halve the size and try again.

<figure data-figure="walk-down"></figure>

### Why it is right

A taken block holds only costs we need, because everything before it is already taken and it doesn't hold too many. A skipped block holds more than we need, so the rest of the search stays inside it, with smaller blocks. Once nothing is left to find, every block with a window cost is skipped. After size 1, exactly `k - 1` costs are added up.

The near-miss is a window of `dist` positions instead of `dist + 1`. On `nums = [10, 1, 50, 1, 50]` with `k = 3` and `dist = 2`, the best starts are 1 and 3. They are exactly 2 apart, so they need a window of three positions. The shorter window returns 61, but the answer is 12.

### Cost

Sorting takes O(n log n) time. Each slide makes two changes and one walk, each O(log n). The whole run is O(n log n) time, whatever `k` and `dist` are. The places and the blocks take O(n) space.

A total can reach 100,000 × 1,000,000,000, so it needs a 64-bit integer.
