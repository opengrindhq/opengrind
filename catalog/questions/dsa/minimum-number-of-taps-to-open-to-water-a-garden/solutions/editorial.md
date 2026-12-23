## Scan every tap at each step

A tap that waters a long stretch looks like a good pick. But if its stretch starts too far on, it leaves dry ground behind it. We need to know which taps are usable now, and which of those to open.

Start at point 0 and grow the watered part to the right. Say it ends at `covered`. The ground just past `covered` needs a tap whose stretch starts at `covered` or before. A tap that starts later would leave a gap.

Several taps may qualify, and we open the one that gets furthest. It waters everything past `covered` that the others would, and more. The picture below runs this on the fourth example. Watch the bars: grey ones can't be used yet, and the blue one is opened.

<figure data-figure="next-tap"></figure>

### Why it gives the fewest

After the first step, no single tap that waters point 0 gets past 5. After the second, no two taps get past 7 without a gap from 0. Each step gets as far as that many taps ever can. So the step that reaches `n` uses the fewest.

### Cost

Now look at the grid in the picture. Every step looks at all `n + 1` taps again. With `k` taps opened, that is O(n × k) time. A garden of 10,000 where every range is 1 needs 5,000 taps, so about 50 million looks. Only a few numbers are stored, so it is O(1) space.

## Best end for each start, one sweep

Most of those looks are wasted. A tap from an earlier step got no further than the one we opened, so it can't help again.

What decides a tap's worth is where its stretch starts and where it ends. If two taps start at the same point, only the one that gets furthest matters. So keep one number for each start: `best[s]` is the furthest end of any tap that starts at `s`. Starts and ends outside the garden are cut to 0 and `n`.

<figure data-figure="by-start"></figure>

Now walk along the starts once. Each time the watered part grows, some new starts come inside it. Read only those, and keep the furthest end seen in `far`. Then open that tap and move `covered` to `far`. Watch the orange boxes: none is read twice.

<figure data-figure="sweep"></figure>

It opens taps with the same ends as the first approach did, because `far` is the furthest end among all the starts inside the watered part. This is a greedy sweep over intervals: always take the usable interval that ends last.

### When there is no answer

Sometimes the new starts bring no end past `covered`. Then no tap waters the ground just after it, and the answer is -1. Without that check the loop would never end. The third example shows it.

<figure data-figure="gap"></figure>

### The near misses

It is tempting to open the tap that stands where the watered part ends. A tap behind or ahead of that point may get further.

<figure data-figure="edge"></figure>

It can even miss an answer. With `ranges = [1, 0, 3, 0, 0]` it gets stuck at 1, but tap 2 waters the whole garden alone.

Taking the tap with the furthest end anywhere fails too. With `ranges = [1, 0, 0, 0, 3, 0, 0]`, tap 4 waters 1 to 6 and leaves 0 to 1 dry. We need tap 0 first, so the answer is 2.

### Cost

One pass fills `best` and one pass reads it, so this is O(n) time. The list `best` has `n + 1` numbers, so it is O(n) space.
