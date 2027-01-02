## Try every wizard for every pair of potions

A potion can't pause once it has started. So if any wizard would still be busy when it arrives, it must start later. The hard part is knowing which wizard that is.

Take one potion with mana `a` and the next with mana `b`. Count the time for each from its own start. This potion leaves wizard `i` after `a × (skill of wizards 0 to i)`. The next one arrives there after `b × (skill of the wizards before i)`. The first time minus the second is how long the next potion must wait for that wizard.

The next potion has to satisfy every wizard, so its wait is the largest of these. Starting any earlier makes two potions meet, and starting any later wastes time.

The picture below shows one pair, with manas 2 and 3. Watch the red stretch: it is the wait one wizard needs.

<figure data-figure="one-gap"></figure>

Wizard 2 needs the longest wait, 5. Starting once wizard 0 is free, after 2, would be too early.

The waits of all the pairs add up to the start of the last potion. Add the time that potion takes to pass every wizard, and we have the answer.

Running sums of skill, called prefix sums, make each wait a quick sum. But with `n` wizards and `m` potions we do that for every wizard and every pair. That is O(n × m) time, about 25 million waits at the limits, and O(n) space.

## Upper hull of wizard points, one binary search per pair

The same few wizards keep winning. Can we find them before we look at any potion?

Put each wizard on a plane. Across is the skill before it, and up is the skill with it added. Its wait is now `a × up − b × across`. The manas change from pair to pair, but the points never move.

Take three points from left to right. Suppose the middle one is on or below the straight line joining the other two. Its wait is then no more than a mix of the waits at the two ends, so it can't beat both. That holds for every pair of manas. We can drop the middle point for good.

The picture below adds the wizards one at a time. Watch the last point on the blue line: it goes when the straight line past it is not below it.

<figure data-figure="drop-points"></figure>

The points that stay form the upper convex hull, the top edge of the whole group. Its stretches get flatter from left to right.

That order helps us search. Moving right along one stretch gains `a × (how far up)` and costs `b × (how far across)`. Steep stretches gain more than they cost, and flat ones don't. So the wait rises, then falls, and a binary search finds the peak.

The picture below runs all three pairs of the fourth example. Each test rules out every point on its losing side.

<figure data-figure="search-line"></figure>

### Why nothing is missed

A point leaves the line only when one of two others is at least as good for every pair of manas. In the search, a stretch that gains nothing means no later stretch gains either, because each is flatter. A stretch that gains means every earlier one did too.

Keep the top edge, not the bottom one. On the fourth example, the bottom edge gives 42, but the answer is 54. A dropped point here is one on or *below* the line.

Use 64-bit integers. The `random-large` test has an answer above 50 trillion.

### Cost

Each wizard joins the line once and leaves at most once, so building it is O(n). Each pair of potions takes one binary search over at most `n` points. Together that is O(n + m log n) time. The sums and the points take O(n) space.
