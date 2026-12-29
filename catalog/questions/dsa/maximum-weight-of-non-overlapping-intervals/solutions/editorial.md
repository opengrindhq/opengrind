## Sort by end and add one pick at a time

Every pick blocks the intervals that share a point with it. It also uses one of only four picks. So how do we know which intervals are worth it?

The simplest way is to try every group of up to four intervals. With 50,000 of them, that is about 2.6 × 10^17 groups, far too many.

A tempting shortcut is to take the heaviest interval first. The picture below tries it on the fourth example.

<figure data-figure="heaviest"></figure>

It fails because one heavy interval can block two others that weigh more together. We have to compare choices, not grab the biggest.

### What can come before the last pick

Look at the picks from left to right, and suppose we know the last one. The other picks must all end before it starts. So for each interval, we ask how many intervals end before it starts.

In the order given, those intervals could be anywhere. Sort by right end, and they are always the first few. One number per interval is then enough. In the picture below, watch the green boxes: they never leave a gap.

<figure data-figure="before"></figure>

The ends are in order, so a binary search finds each count.

### One more pick each round

Now keep a grid of best totals. The column says how many of the first intervals we may use, and the row how many picks. Each round fills one row in two moves:

- **Take.** Make each interval the last pick. Its total is its weight plus one box of the row above, in the column its count names.
- **Keep the best.** Go left to right, keeping the largest take total so far. An interval that doesn't improve it is skipped.

In the picture below, the blue interval adds the green box. Row 4 holds the answer in its last box.

<figure data-figure="rounds"></figure>

Saving the best total for each smaller case, then building on it, is called dynamic programming.

### Why it's correct

The best choice for a box either uses its newest interval or skips it. If it skips it, the box to the left already has the total. If it takes it, that interval is the last pick. The others come from the ones that end before it, with one pick fewer. The row above holds the best total for exactly that.

Three slips break it:

- **The shared point.** An earlier interval must end strictly before this one starts. For `[1, 3, 2]` and `[3, 5, 5]` the answer is 5. Allowing the shared point gives 7.
- **The wrong row.** Taking an interval must add to the row above. Adding to the row being filled uses no extra pick, so the limit of four is lost. On the fourth example that gives 19, not 18.
- **Small integers.** Four weights of 10^9 add up to 4 × 10^9, too big for 32 bits. Use a 64-bit total in C++ and Java.

### Cost

Sorting takes O(n log n) time, and so do the `n` searches. The four rounds each do constant work per interval, which adds O(n). So the time is O(n log n). The code keeps only the last row and the one being filled, so the space is O(n).
