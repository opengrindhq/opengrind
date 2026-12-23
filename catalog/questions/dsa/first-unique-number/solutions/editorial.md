## Count the whole line again on each show

A new value can only join the back, but it can change the answer at the front. Add a second copy of the first unique number, and the answer moves to a number further back, or there is none.

The simplest way is to work the answer out from nothing each time. `showFirstUnique` counts every value in the line. Then it reads from the front and returns the first value whose count is 1. `add` only appends.

The picture below runs the third example, one call per step. Watch how many numbers each show counts.

<figure data-figure="recount"></figure>

Every answer is right, but the three shows count 4, 5 and 6 numbers. Most of those counts were known already.

One show takes O(n) time, where `n` is the length of the line. With 100,000 values and tens of thousands of shows, that is billions of steps. The space is O(n), for the line and the counts.

## Keep counts, and drop repeated values from the front

First, stop throwing the counts away. Keep one count per value in a hash map, a table that finds a value's count in one step. `add` raises the count and appends the value.

We still have to find the first count of 1 without reading the whole line. The key is that no value ever leaves the line, so a count never goes down. Once a number repeats, it can never be unique again.

So a repeated number at the front is of no more use. `showFirstUnique` drops it for good, and keeps dropping until the front has count 1. That front is the answer. If the line runs empty, the answer is `-1`.

The picture below runs the same example. Each step drops one number. Watch the crossed numbers in the top row: no later show looks at them again.

<figure data-figure="drop-front"></figure>

Repeats further back stay where they are until they reach the front. Leaving work until it is needed like this is called lazy removal, and the line is a queue: values join at the back and leave from the front.

### Why it's correct

Every number we drop has a count above 1, so it is not the answer now and never will be. Every number in front of the one we return was dropped that way. The number we return has count 1. So it is unique, and nothing unique stands before it.

Three near-misses break this:

- **Checking only the front.** Start with 2, 2, 3. The front repeats, but the answer is 3, not `-1`. Keep dropping until the front is unique.
- **Returning the newest unique number.** Start with 1, 2. Both are unique, and the answer is 1, the one nearest the front.
- **Ignoring an `add` of a value already in line.** Start with 7 and add 7. The count must rise to 2, so the answer is `-1`.

### Cost

One show can drop many numbers. In the last show above it drops three. But each number joins the line once and is dropped at most once, so all the drops together cost no more than all the joins.

Starting the line takes O(n) time. After that each call is O(1) on average over the whole run, which is called amortized O(1). The space is O(n), where `n` counts every value that joins: the queue and the counts.
