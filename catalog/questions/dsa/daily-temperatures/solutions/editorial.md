## Scan forward from each day

The warmer day may be tomorrow, or weeks away, or never come. From one day alone we can't tell how far to look.

The simplest way is to go and look. For each day, check the days after it in order. Stop at the first strictly warmer one and write down the gap. If the list ends first, the answer is 0.

The picture below does this on the fourth example. Its grid has a cell for every pair of days, and each step fills one row.

<figure data-figure="scan-each-day"></figure>

This is correct, because it stops at the first warmer day and misses none before it. But notice column 4. Days 1, 2 and 3 all look ahead and find the same warm day, each on its own.

On a list that never rises, every day looks all the way to the end. For 100,000 days that is about 5 billion looks. So this is O(n²) time, which is too slow. The list of answers takes O(n) space.

## Monotonic stack of waiting days

Turn the question round. Don't ask each day to look ahead. Let each new day answer the earlier days that are still waiting for it.

Which ones does it answer? **If a day is still waiting, no later day so far was warmer than it. So the waiting days never get warmer from oldest to newest, and the newest is always the coldest.**

So a new day checks the newest waiting day first. If that one is colder, it has its answer, and we check the next. If it is not colder, no older one is either, and we stop. Then the new day starts to wait too.

We only add and remove at the newest end, so the waiting days are a stack. Because its temperatures never rise from bottom to top, it is called a monotonic stack. We store day numbers, since a day number gives both the gap and the temperature.

In the picture below, watch the blue columns: they never rise from left to right. Then watch day 4 answer three days and stop at day 0.

<figure data-figure="waiting-days"></figure>

### Why nothing is missed

A day comes off the stack at the first warmer day, because any earlier one would have taken it off already. A day left at the end never met a warmer one, so its 0 is right.

The last picture runs the same code beside the grid of pairs. A pair is crossed out for one of two reasons. Its row's day already has an answer, or a day nearer the top was not colder than today.

<figure data-figure="skipped-looks"></figure>

Two slips break this:

- **Taking off equal days.** Writing `<=` in place of `<` lets an equal day count as warmer. On `[70, 70, 71]` it gives day 0 an answer of 1. The right answer is 2.
- **Checking only tomorrow.** On `[73, 72, 74]`, day 0 would get 0. Its warmer day comes 2 days later.

### Cost

One day may take many others off, so the loop inside a loop looks slow. But each day goes on the stack once and comes off at most once. Each day also makes at most one check that finds nothing. So the whole run is O(n) time.

If the list never rises, every day stays on the stack, so it is O(n) space.
