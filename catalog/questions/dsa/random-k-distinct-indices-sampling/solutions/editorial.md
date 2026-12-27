## Draw again after every repeat

One random index is easy. The hard part is getting several with no repeats, and still giving every index a fair chance.

First choose the count. `k` must be able to equal `low`, `high` and everything between. That is `high - low + 1` values.

Then draw an index from 0 to 11. If it is new, keep it. If it is already taken, throw it away and draw again. Stop when `k` are kept.

The picture below runs this on the fourth example. Watch the bottom row: the crossed-out draws gave us nothing.

<figure data-figure="redraw"></figure>

The answer is fair, because each draw treats all the free indices alike. The trouble is the waste, and it grows as more indices are taken. When eleven are taken, only one draw in 12 is useful, so the last index needs 12 draws on average. Collecting all twelve takes about 37 draws on average. No limit is certain, because an unlucky run can go on longer.

A list of which indices are taken makes each check one step. It takes O(12) space.

## Swap each pick to the front

Repeats happen because taken indices stay among the ones we draw from. So put all twelve in a list, and take each one out once it is picked.

Removing from the middle leaves a gap, and closing it means shifting everything after it. But the order of the unused indices doesn't matter, since we draw from them at random. One swap can fill the gap instead.

Keep the picks at the front of the list and the unused indices behind them. At spot `i`, pick a random spot `j` from `i` to 11, and swap the two. The picked index is now settled at `i`. The index that was there moves to `j`, still unused.

The picture below runs this on the same example. The tinted spots in the top row are the ones a pick can choose from. That part starts one spot later each time, so a settled index is never drawn again.

<figure data-figure="swap-forward"></figure>

The first `k` spots are the answer. This is the Fisher-Yates shuffle, stopped after `k` steps.

### Why it is correct and fair

The list holds every index once, and a swap never copies or loses one. So the first `k` spots always hold `k` different indices.

The first pick has 12 equally likely choices, the next has 11, and so on. For `k = 2` that makes 12 × 11 = 132 equally likely runs, one for each ordered pair.

A tempting mistake is to pick `j` from the whole list every time. The indices still come out different, so every test passes. But two picks then make 12 × 12 = 144 runs, shared among 66 possible pairs. 144 doesn't divide by 66, so some pairs come up more often than others.

The count has a trap too. Python's `randrange(low, high)` stops one short of `high`. The test `full-range-trap` asks for exactly 12. That call then has nothing to pick from, and it crashes.

### Cost

Building the list takes 12 steps, and each pick is one swap. That is O(k + 12) time, with no wasted draws. The list takes O(12) space.
