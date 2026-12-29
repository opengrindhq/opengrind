## Widest stretch per value

Every slot must end on the same value, but you don't know which value, or how long each one takes to get everywhere.

Slots only copy, so no new value ever appears. The final value is one that is already in the circle. That means we can try each value in turn, work out how fast it could fill the circle, and keep the fastest.

The simplest way is to act it out. Pick a value, spread it one slot to each side every second, and count until the circle is full. Reaching all `n` slots takes O(n) work even if we never visit a slot twice. With 100,000 different values, that is 10 billion slot visits. We need each value's time without visiting the slots it fills.

### How long one value takes

A value moves at most one slot a second. So a slot waits as many seconds as there are steps to its nearest copy.

The picture below lets two values spread through the last example. Watch where the largest number lands in each row.

<figure data-figure="spread"></figure>

The slowest slot is always in the middle of a stretch between two neighbouring copies. The stretch fills from both ends at once. If the copies are `gap` steps apart, no slot between them is more than half of `gap` from an end. So the stretch takes `gap // 2` seconds, rounded down.

Rounding down is right because a slot is a whole number of steps from each copy. With 3 steps there are two slots inside, and each one touches a copy. One second is enough.

All stretches fill at the same time, so a value is ready when its widest stretch is. We never need to look inside a stretch: two positions give its time.

### The walk

Group the slots by value first, in a hash map from each value to the list of its positions. One pass from left to right leaves every list in order, so neighbouring copies sit side by side in it.

Then measure the stretches of each value. The circle adds one that is easy to miss: from the last copy, across the join, to the first copy. Its length is `where[0] + n - where[-1]`.

The picture below measures every stretch in the example. Watch the table: each value's longest stretch gives its seconds, and the smallest of those is the answer.

<figure data-figure="stretches"></figure>

The value 70 has one copy, and it needs no special case. Its last copy is also its first, so the stretch across the join is `n` steps, the whole circle.

### Why it's correct

No slot can hold a value sooner than its distance to the nearest copy. Every slot can reach that time, by copying from the side of the nearest copy as soon as the value arrives. So half the widest stretch is exactly the time for that value, and trying every value finds the best one.

Leave out the stretch across the join and `[2, 2, 5, 5]` goes wrong. Each value's copies are 1 step apart inside the list, so the time looks like 0. The other way round is 3 steps, so the answer is 1.

### Cost

Grouping visits each slot once. Each position then starts exactly one stretch, so there are `n` stretches in total across all values. That is O(n) time. The lists hold `n` positions between them, so it is O(n) space.
