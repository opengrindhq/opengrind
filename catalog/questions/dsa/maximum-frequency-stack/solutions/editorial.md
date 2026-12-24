## Scan the stack on every pop

A normal stack gives up its top. This one gives up its most frequent value, and that value may be buried under newer ones.

The simplest way is to go and look. Keep every value in a list, newest at the end. A push adds to the end. A pop counts how many copies each value has and finds the highest count. Then it walks down from the top and removes the first value with that count.

The picture below steps through the fourth example, one call at a time.

<figure data-figure="scan"></figure>

It follows the rule word for word, so it is always right. But every pop counts the whole list again, because the last count was thrown away.

For n values in the stack, a pop takes O(n) time and a push takes O(1). The `drain-distinct` test pushes about 10,000 values and pops them all, which is about 50 million values counted. Space is O(n).

## A stack for each frequency

Keeping the counts between calls is easy: add one on a push, take one off on a pop. That tells us how often each value appears. It doesn't tell us which of the tied values is newest.

So give every copy a level. A value's first copy goes on level 1, its second on level 2, its third on level 3. Each level is a stack of its own, with the newest value on top. **The top of the highest level is always the answer.** Every value there ties for the most copies, and the last one to arrive is the newest.

In the code, `count` holds the copies of each value, `groups[f]` is level `f`, and `max_count` is the highest level in use.

The picture below runs the same calls. Watch the first pop: 8 is the newest value, but 3 is alone on level 3.

<figure data-figure="levels"></figure>

After a pop, nothing has to move. The value's older copies already lie on the levels below.

When a level runs empty, the highest level drops by exactly one. The value just popped still has a copy on the level below, so that level can't be empty. No search is needed.

### Why it is correct

A value with 3 copies has one entry on each of levels 1, 2 and 3, oldest at the bottom. So its newest copy is on its highest level.

The highest level in use therefore holds exactly the values with the most copies, each shown by its newest copy. They were added in push order, so the top one is nearest the top of the whole stack.

### Two traps

Lower the count on every pop. If you don't, the next push of that value lands one level too high. The picture below shows this on the `stale-counts` test.

<figure data-figure="stale"></figure>

Take the newest value on a tie, not the oldest. If each level gave up its oldest value first, the `ties-recent` test would fail. It pushes 1, then 2, and the pop must return 2.

### Cost

Each call does a few steps on a hash map and one stack. That is O(1) time per call on average, since a hash map lookup is O(1) on average.

Each copy in the stack has one entry on one level, and `count` has one number for each different value ever pushed. So space is O(n) for n pushes.
