## Round up the largest fractions

Each price has only two choices, down or up. But the choices are tied together, because the rounded values must add up to the target.

The simplest way is to try every mix of downs and ups. With `n` prices that can be 2^n mixes, and 30 prices already give a billion. We need to know which prices should go up without trying them all.

### How many go up

Start by rounding every price down. This gives the smallest sum there is, and it is easy to work out. We count what is left over in thousandths, so every error is an integer.

The picture below does this on the fourth example. Watch the sum against the target.

<figure data-figure="all-down"></figure>

A price that goes up instead of down adds exactly 1 to the sum. So the number of ups is fixed: `k = target - floor_sum`, which is 3 here. The only question left is which 3.

Sometimes no choice works. The picture below shows the second example, where the smallest sum is already too large.

<figure data-figure="out-of-reach"></figure>

The target can be too high as well. A whole price can't go up, so there are at most as many ups as prices with something left over. If `k` is below 0 or above that count, return `"-1"`.

### Which ones go up

Take a price with 900 left over. Going down costs 900, and going up costs only 100. In general, a price with `down` left over costs `1000 - down` if it goes up.

Here is the insight: the more a price has left over, the less it costs to send it up. So sort what is left over, largest first, and send up the first `k`.

The picture below draws both errors of each price as lines. Together they are always 1000 long, so a long line down comes with a short line up.

<figure data-figure="cheapest-up"></figure>

The last up makes the total error grow from 1050 to 1250. We still need it, because the sum must be exactly 13.

### Why it's correct

Sending a price up changes the total error by `1000 - 2 × down`, whichever other prices go up. A larger `down` makes that change smaller.

Now take any other choice of `k` prices. It uses some price we left down, in place of one we sent up. The one we left down has no more left over, so its change is at least as large. The other total is never lower. Taking the cheapest choice at each step is called a greedy algorithm, and comparing by a swap is an exchange argument.

The trap is starting with the smallest amount left over, because a small number looks cheap. The picture below does that with the same prices.

<figure data-figure="smallest-first"></figure>

The test `trap-ascending` catches it with two prices, 0.100 and 0.900, and a target of 1. This order returns 1.800, but the answer is 0.200.

### Cost

Reading the prices takes O(n) time, and sorting what is left over takes O(n log n). The sorted list takes O(n) space.

The total stays an integer until the end. Then `total / 1000` is the part before the point, and `total % 1000`, padded to three digits, is the part after it.
