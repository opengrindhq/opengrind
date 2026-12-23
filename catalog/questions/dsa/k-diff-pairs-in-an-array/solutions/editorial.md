## Check every pair of positions

Finding two numbers that are `k` apart is easy. The hard part is counting each pair of values once, when a number may appear many times.

The simplest way is to compare every two positions. If their gap is `k`, put the two values in a set, smaller first. A set keeps one copy of each entry, so a repeated pair changes nothing. Its size is the answer.

The picture below walks the first example, `nums = [1, 9, 4, 6, 9]` with `k = 3`. Each step measures one pair. Watch the last one: 6 and the second 9 have the right gap, but the set already holds (6, 9).

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 10,000 numbers make about 50 million pairs, so this is O(n²) time. The set takes O(n) space: each value can be the smaller one of only one pair.

## Count each value once

That last fact is the way out. If 6 is the smaller value of a pair with gap 3, the larger one must be 9. No other number will do. So each value has one question to ask: is the number `k` above me in the list?

First walk the list and count how often each value appears, in a table from value to count. A table that finds an entry by its key like this is called a hash map. Now a repeated value has one entry, so it asks once.

Then, for each value in the table, look up `value + k`. If it is there, count one pair.

The picture below runs this on the same list. Watch how 4 and 9 find nothing above them. Their pairs are counted from below, at 1 and at 6.

<figure data-figure="look-up"></figure>

Four look-ups did the work of ten comparisons.

### When the gap is zero

With `k = 0`, the number `k` above a value is the value itself. The look-up always succeeds, even when there is only one copy. But a pair needs two positions.

So this case asks a different question: does the value appear at least twice? The count already has the answer. The picture below runs the third example, `nums = [5, 5, 3, 8, 1]`.

<figure data-figure="zero-gap"></figure>

### Why nothing is missed

When `k` is above zero, every pair has one smaller value, and that value asks for exactly the other one. So each pair is found, and only once. Looking both up and down would count it twice.

When `k` is zero, a value makes one pair if it has two or more copies, and none otherwise. Skip this case, and `[6, 8, 6, 2]` with `k = 0` returns 3. The answer is 1, because only 6 has a second copy.

### Cost

One pass counts the numbers, and one pass asks for each different value. A look-up takes constant time on average, so this is O(n) time. The table holds at most one entry for each number, so it is O(n) space.
