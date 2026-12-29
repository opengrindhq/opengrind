## Make the moves one at a time

Working out how far each entry must move is easy. The hard part is sharing: one move can push many neighbors together, and we want as much sharing as possible.

Call `target[i] - nums[i]` the need of position `i`. A positive need means steps up, a negative one means steps down. A single move can't go both ways, so neighbors share it only while their needs have the same sign.

That suggests a direct method. Find the first entry that is still wrong. Stretch a run from it over every neighbor that must go the same way, move the run by one, and count it.

The picture below does this on the fourth example. Each `+` or `−` is one step an entry needs. Watch where each run begins and where it has to end.

<figure data-figure="runs"></figure>

The count is right, but making the moves is slow. One entry going from 1 to 10^8 takes almost 10^8 moves, and each move can touch every entry. That is O(n × moves) time and O(n) space. We should count the moves without making them.

## Add up the steps between neighbors, then halve

Every move is an unbroken run, so it has exactly two ends. **Count the ends, and half of that is the number of moves.**

The ends are easy to see from the needs. Put a need of 0 before the first entry and after the last. If the need goes from 1 to 3, two runs begin there. If it goes from 3 to −1, three runs going up end and one going down begins. Either way, the number of ends is the size of the change.

So one walk is enough: add up the size of every change between neighboring needs, then halve the total. The list of these changes is called a difference array. We never store it, because each change needs only the need before it.

The picture below counts the ends on the same example. The `change` line fills in as we go, and the last column is the zero after the end.

<figure data-figure="count-ends"></figure>

### Why no plan does better

Take any move at all, on any run. Every entry inside shifts by the same amount, so the changes between them stay as they were. Only the changes at the two ends of the run differ, by 1 each. So one move takes at most 2 off the total, and the total must reach 0. That needs at least half the total.

Half is also enough. The needs start and end at 0, so if any need is left, there is a rise and a fall. Take one of each, and move the run between them by one, in the direction that shrinks both. Each gets 1 smaller, so the total drops by exactly 2. This is also why the total is always even.

### The step people forget

The change after the last entry counts too. Since rises and falls add up to the same amount, some people add only the rises and skip the halving. That works only if the rise back to 0 past the end is counted. A list that finishes on a negative need has its last rise there. The picture below stops one step too soon.

<figure data-figure="last-end-missed"></figure>

On `nums = [1, 2]` and `target = [2, 1]` the same mistake returns 1, and the answer is 2.

### Cost

The loop looks at each entry once, so it is O(n) time. It keeps only the previous need and the total, so it is O(1) space.

The total can pass 10^13, with 100,000 changes of up to about 2 × 10^8 each. In C++ and Java it needs a 64-bit integer.
