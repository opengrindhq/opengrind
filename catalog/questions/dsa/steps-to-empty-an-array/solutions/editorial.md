## Simulate the queue

Only the smallest number left may leave, and it is rarely at the front. Everything before it has to move to the back first.

The simplest way is to follow the rules. Keep the array as a queue, a line that loses numbers at the front and gains them at the back. Move the front number to the back until the smallest one left arrives. Then remove it. Count every move and every removal.

The picture below plays example 4, `nums = [5, 2, 1, 8, 3]`. Each step ends with one removal.

<figure data-figure="play-queue"></figure>

It is correct, because it does exactly what the rules say. But a descending array of 100,000 numbers takes about 5 billion operations. That is O(n²) time in the worst case, and O(n) space for the queue. We need to count many moves at once.

## Walk the values in order with a Fenwick tree

Leave the numbers where they are, and let the front move instead. Picture the array as a circle. Moving a number to the back is the same as the front stepping past it.

The order of removal is known before we start: smallest to largest. So we know every stop of the front. The only question is how many numbers it passes on the way to each one.

The picture below makes the same five removals. Watch the crossed-out spots. A removed number is no longer in the array, so stepping over its spot costs nothing.

<figure data-figure="walk"></figure>

So the moves for one removal are the numbers **still there** between the front and the next spot. Two counts give that number. Let `before(p)` be how many numbers are left in the first `p` spots.

- **Next spot at or after the front:** the moves are `before(pos) - before(front)`.
- **Next spot behind the front:** the walk runs to the end and starts again. The moves are `before(n) - before(front) + before(pos)`.

### Counting what is left

Scanning the spots for every count would be O(n²) again. Instead, keep a count for each of `n` blocks of spots. Block `i` covers the last few of the first `i` spots. How many is the lowest set bit of `i`, the value of the last 1 in its binary form.

<figure data-figure="blocks"></figure>

To get `before(p)`, read block `p`. Then subtract its size from `p` and read the block there, until `p` is 0. For the first 3 spots, that is block 3 and then block 2. Removing a number lowers only the blocks that cover its spot. These block counts are called a Fenwick tree, or binary indexed tree.

The last picture runs the same five removals on the tree.

<figure data-figure="block-counts"></figure>

### Why nothing is missed

Between two removals, the front passes each number left at most once, so no number is counted twice. Every number it passes is larger than the next one to leave, so each costs exactly one move.

The trap is counting spots instead of numbers. On `nums = [2, 1, 3]`, the front goes from spot 2 round to spot 0, and later from spot 1 to spot 2. The second walk crosses the empty spot of the 1. Counting it gives 6, but the answer is 5.

The total can pass 2 billion, so it needs a 64-bit integer.

### Cost

Sorting takes O(n log n) time. Each removal makes at most three counts and one update, and each of those touches at most about log n blocks. So the whole walk is O(n log n) time. The order and the tree take O(n) space.
