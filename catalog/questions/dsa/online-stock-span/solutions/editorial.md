## Look back through every earlier day

A span can stop at yesterday or reach back to the first day. Today's price alone doesn't tell us how far to look.

The simplest way is to look. Keep every price. For a new price, count back from today, one day at a time, while the price is at most today's. Stop at the first higher one.

The picture below does this on the fourth example.

<figure data-figure="scan-back"></figure>

The count is the definition of the span, so it is correct. But watch the 3 on day 3. Day 4 counts it, and day 6 counts it again. The calls keep walking over days they have already counted.

When prices never fall, every call walks back to day 1. Over 10,000 calls that is about 50 million steps. Each call is O(n) in the worst case. Storing the prices takes O(n) space.

## Keep a stack of runs

Look at day 4 in the picture above. Its price is 4 and its span is 3, so it covers days 2, 3 and 4. All three prices are at most 4.

**If a later price reaches back to day 4 and is at least 4, it covers that whole run. So we can add 3 to its span in one step.** Days 2 and 3 never need to be looked at again.

So we keep one entry for each run: its price and the number of days it covers. A new price starts with a span of 1, for today. Then it checks the newest entry:

- If that price is at most today's, take the entry off and add its days to today's span. Then check the next one.
- If it is higher, or there is no entry left, stop.

Then put today on as a new entry, with its full span.

We only add and remove at the newest end, so the entries are a stack. In the picture below, watch the crosses. Those days have been taken into a later run. On day 6, one step takes in three days at once.

<figure data-figure="runs"></figure>

### Why nothing is missed

The entries sit side by side and cover every day so far. So when one comes off, the next covers the days just before it, and no day is skipped.

The run also stops in the right place. An entry's price belongs to the last day of its run, the first day we would meet going back. If that price is higher than today's, the count must end there.

The prices left on the stack always fall from bottom to top. Today goes on only after everything at most its price has come off. A stack kept in order like this is called a monotonic stack.

Equal prices must come off too. The test `ties-break-streak` has prices 6, 6, 2, 6. Code that takes off only lower prices gives the last 6 a span of 2, but the answer is 4.

Adding one to yesterday's span is not enough either. With 5, 1, 3, 2, 4, yesterday's 2 has a span of 1, so the 4 would get 2. Its span is 4, because the run of the 3 comes off as well.

### Cost

One call can take many entries off. But each day goes on the stack once and comes off at most once. So `n` calls do O(n) work in total, which is O(1) amortized per call, meaning averaged over all the calls.

If prices keep falling, nothing ever comes off. The stack then holds every day, so the space is O(n).
