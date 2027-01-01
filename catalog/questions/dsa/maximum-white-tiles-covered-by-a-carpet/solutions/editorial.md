## Try every start

The carpet can start on any tile, and one range can hold a billion tiles. Trying every tile is hopeless. We need to know which few starts could be the best.

Put the carpet down anywhere, then slide it. The picture below does this twice on the last example. Watch the count in the last column.

<figure data-figure="slide"></figure>

There are two cases:

- **It starts on a tile that isn't white.** Slide it right to the next range. It drops only tiles that aren't white, so it loses nothing.
- **It starts inside a range.** Slide it left to that range's first tile. Every slide gains a white tile at the front and loses at most one at the back.

Either way the count never falls. So some best carpet starts on the first tile of a range, and those are the only starts to try.

For one start, the carpet ends on `start + carpet_len - 1`. Look at every range and count the tiles the two share.

<figure data-figure="scan"></figure>

This is correct, but each of the `n` starts checks all `n` ranges. That is O(n²) time and O(1) space. With 50,000 ranges it is 2.5 billion checks, which is too slow.

## Slide a window over the sorted ranges

The scan adds up the same ranges again for every start. Yet the carpets from two nearby starts often cover many of the same ranges. To use that, sort the ranges by their first tile.

Now look at one carpet. The ranges it covers from first tile to last sit next to each other in the sorted list. After them comes at most one range that the carpet cuts short. So each count has two parts:

- **The whole ranges.** Keep a running total: how many white tiles come before each range. The total at one range minus the total at an earlier one gives the tiles between them. These totals are called prefix sums.
- **The cut range.** The carpet reaches into it from its first tile to the carpet's end, so add those tiles.

We still have to find the cut range. Call `reach` the first range the carpet doesn't cover to its last tile. When the start moves right, the carpet's end moves right too. Every range that was covered to its last tile still is, or is now behind the start. So `reach` never moves back.

The picture below walks the last example. Watch the two markers: both only move right.

<figure data-figure="walk"></figure>

The second carpet wins with 3 tiles. It covers the range 4 to 5 whole, then the first tile of the range 7 to 8. Keeping a stretch between two markers that only move forward is called a sliding window.

### Where it goes wrong

The cut range is the trap. Leave it out, and `partial-tail-trap` returns 3 when the answer is 4. Count it whole, and the last example returns 4 when the answer is 3.

The sort matters as well. In the given order, the ranges next to each other in the list may be far apart on the floor. On `unsorted-mixed` that mistake returns 12, with a carpet of only 5 tiles.

### Cost

Sorting takes O(n log n) time. After that, each marker passes each range at most once, so the walk is O(n). The total is O(n log n). The sorted copy and the running totals take O(n) space.
