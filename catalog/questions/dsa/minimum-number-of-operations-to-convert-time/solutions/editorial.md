## Work out every smaller gap

Many mixes of steps turn one time into the other. We need the mix with the fewest, and we don't yet know which size is safe to use.

First, drop the clock. `HH:MM` is `HH × 60 + MM` minutes after midnight. Subtract the two times and only the gap in minutes matters.

Now think about the last operation. It added 1, 5, 15 or 60 minutes. Before it, a smaller gap had been covered. So the answer for a gap is one more than the smallest answer one step back.

That lets us solve every gap from 1 minute upward, and each one reads only answers we already have. Solving small cases first and reusing them is called dynamic programming.

The picture below goes from 04:50 to 05:00, a gap of 10. Each arrow is one operation, and it starts at a box that is already final. Watch box 5, where a step of 5 fits for the first time.

<figure data-figure="smaller-gaps"></figure>

This is correct, because every possible last step is tried. Each box takes a few looks back, so it is O(gap) time. The boxes take O(gap) space. The gap is at most 1,439 minutes, so it is fast enough. But it solves every smaller gap to answer one.

## Take the largest steps first

These four sizes are special: each one fits exactly into the next. Five 1s make a 5, three 5s make a 15, and four 15s make a 60. So a full group of small steps can always be swapped for one bigger step.

The picture below covers the same minutes with each size in turn. Look at how the cuts line up, and how many operations each swap saves.

<figure data-figure="swaps"></figure>

A best plan can't hold a group that could still be swapped. That decides the whole plan: use as many 60s as fit, then as many 15s, then 5s, then 1s. Taking the biggest choice that fits each time is called a greedy method.

For each size, divide the minutes left by the size to get how many fit. The remainder goes on to the next size. The picture below does this from 09:40 to 11:13. The gap is cut down from its right end.

<figure data-figure="cut-down"></figure>

### Why nothing is missed

Could a best plan use fewer 60s than fit? Then smaller steps would have to cover at least a full hour. But without a group to swap, there are at most four 1s, two 5s and three 15s. Together they cover 4 + 10 + 45 = 59 minutes, which is not enough.

The same holds for the smaller sizes. Four 1s and two 5s cover 14 minutes, less than a 15. Four 1s cover less than a 5. So every count is forced.

This depends on the sizes. With steps of 1, 20 and 50, a gap of 60 would go wrong: 50 and ten 1s is eleven operations, but three 20s is three. There, the first approach is the one to use.

### Two easy slips

Leaving out the 15 still gives a valid plan, but not the shortest. From 10:00 to 10:15 it uses three 5s and returns 3, when one step is enough.

Dropping the colon and subtracting is wrong too. From 04:50 to 05:00 that gives 50, as if an hour had 100 minutes. The gap is 10.

### Cost

There are always four sizes, and each needs one division and one remainder. That is O(1) time and O(1) space.
