## Check every earlier event

Taking an event blocks every event that shares a day with it. It also uses up one of your `k` picks. So how do we know which events are worth it?

A tempting rule is to take the most valuable event first. The picture below tries it on the fourth example, where `k` is 2.

<figure data-figure="best-first"></figure>

The rule fails because one valuable event can block two others that are worth more together. We have to compare taking each event with skipping it.

Put the events in order of their last day, and keep a grid of best totals. A row says how many picks are allowed. A column says how many of the first events we may use. For each event there are two choices:

- **Skip it.** The total is the box to the left: same picks, one event fewer.
- **Take it.** That uses one pick, so look in the row above. Find the best total there among events that end before this one starts, and add this event's value.

The larger one goes in the box. In the picture below, watch the row above. Green boxes fit before the blue event, and crossed-out ones clash with it. The orange box is the total for skipping.

<figure data-figure="scan"></figure>

The bottom right box is the answer. It allows all `k` picks and all the events.

This is correct, but each box checks every earlier event. With `n` events, that is O(k × n²) time. For 100,000 events and 10 picks, it is about 50 billion checks. Only the row being filled and the one above are kept, so the space is O(n).

## Sort by end day and fill one row per count

Look at the green boxes again. They always sat together at the start of the row, and we always added to the last of them. The picture below shows why.

<figure data-figure="front"></figure>

So one number per event is enough: how many events end before it starts. The last days are in order, so a binary search finds that number quickly. It is the same for every row, so we find it once.

A box for more of the first events is never lower than a box for fewer. So the last box that fits is the best one, and the others needn't be read. In the picture below, each step reads two boxes: one to add to, in green, and one for skipping, in orange.

<figure data-figure="two-boxes"></figure>

Saving the best total for each smaller case, then building on it, is called dynamic programming.

### Why it's correct

The best choice for a box either uses its newest event or it doesn't. If it doesn't, the box to the left already has the total. If it does, everything else chosen must end before that event starts, with one pick fewer. The row above has the best total for exactly that.

Two slips break it:

- **The shared day.** Both ends are included, so an earlier event must end strictly before this one starts. For `[1, 2, 5]` and `[2, 3, 5]` with `k = 2`, the answer is 5. Allowing the shared day gives 10.
- **The wrong row.** Taking an event must add to the row above. Adding to the row being filled spends no extra pick, so one pick can count several events.

### Cost

Sorting takes O(n log n) time, and so do the `n` searches. Then there are `n × k` boxes, each with constant work. The total is O(n log n + n × k). Only two rows are kept, so the space is O(n).
