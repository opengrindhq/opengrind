## Extend from every start

One long fall hides many periods. Three days at 6, 5 and 4 hold six of them: three single days, two pairs and the whole block. We have to count them all without listing them all.

First, the simple way. Pick a first day and read right while each price is exactly one below the day before. The first day alone is a period, and each day read after it ends one more. Stop at the first price that breaks the fall, because every longer block from this start holds that break too.

The picture below runs this on `prices = [8, 7, 9, 6, 5, 4]`. The grid has a cell for every block of days: its row is the first day, its column is the last. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 10. It is correct because every start is tried, and each walk counts every period from its start.

But look at the last three steps. They read the same fall again and again. If 100,000 days fall by one each day, that is about 5 billion reads. This is O(n²) time and O(1) space, which is too slow.

## Track the smooth run ending on each day

Count the periods by their last day instead of their first. How many periods end on one particular day?

**The price is exactly one below the day before.** Take each period that ended the day before. This day makes it one longer, and it is still a period. The day alone is one more. So the count is one more than it was the day before.

**It is anything else:** a rise, the same price or a bigger fall. No period can cross that step. Only the day alone is left, so the count is 1.

This count is also the length of the smooth run that ends on this day, so the code calls it `run`. One comparison gives it, and we never walk back.

The picture below reads the same prices. Watch the blue cells: each one gains a green cell to its right, and the day alone adds one below.

<figure data-figure="by-last-day"></figure>

This is a small case of dynamic programming: each day's answer comes from the answer for the day before.

### Why nothing is missed

Every period has exactly one last day, so it sits in exactly one column. Each column adds its own periods and nothing else. So none is missed and none is counted twice.

When the fall breaks, the count goes back to 1, not 0, because a single day is a period. Going back to 0 would make `[7]` return 0 instead of 1.

### A fall must be exactly one

It is tempting to test only whether the price went down. The picture below shows what that lets in.

<figure data-figure="any-fall"></figure>

Every red block crosses the fall from 9 to 6. One wrong step spoils each later day of the run, so the code returns 13 instead of 10. The shortest list that shows it is `[5, 1]`: the answer is 2, and this code returns 3.

### Cost

Each price is read once with constant work, so this takes O(n) time. We keep only the count and the total, so it takes O(1) space.

If all 100,000 days fall by one, the total is 5,000,050,000. That is too big for a 32-bit integer, so use `long long` in C++ and `long` in Java.
