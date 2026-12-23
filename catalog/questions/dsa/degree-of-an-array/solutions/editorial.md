## Rescan the list for each value

Counting copies is easy. The hard part is knowing where the shortest piece starts and ends, because there are so many pieces to try.

Look at one value instead of one piece. Call the most copies any value has the top count, which is the list's degree. A piece reaches it only by holding that many copies of some value. No value has more copies than that in the whole list, so the piece must hold every copy of its value.

The shortest piece with every copy runs from the first copy to the last. Its length is `last - first + 1`. So each value with the top count offers one length, and the answer is the smallest of them.

The simplest way reads the list again for each value. First it counts every value to find the top count. The picture below starts there, on the fourth example. Each step counts one value again and, if it has the top count, finds its first and last copies.

<figure data-figure="rescan"></figure>

This is correct, but it is slow when there are many different values. With `n` numbers and `d` different values, it takes O(n × d) time. That is about 1.6 billion reads just to count once, for 50,000 numbers with 32,000 different values. The set of values takes O(d) space.

## Record first, last and count in one pass

Reading the list for 11 passes every 12 and 13 as well, and ignores them. Nothing stops us from noting all the values in the same walk.

For each value, keep three things in hash maps, tables that find an entry by its value:

- `first`: where it first appeared. Set once, then never changed.
- `last`: where it appeared most recently. Updated at every copy.
- `count`: how many copies so far.

In the picture below, watch the stretches grow. Each number changes only its own row.

<figure data-figure="walk"></figure>

Now the list itself is no longer needed. Take the highest count from the table, then go through the values once. A value with fewer copies is skipped, however short its stretch is. Among the rest, keep the smallest length.

<figure data-figure="choose"></figure>

### Why it's correct

A piece with the right degree holds every copy of some value with the top count. So it covers that value's whole stretch, and can't be shorter than it. The stretch itself also has the right degree. So the shortest stretch among those values is the shortest piece.

### Two traps

**Ties.** Stopping at the first value with the top count is wrong. In `[5, 1, 5, 2, 2, 2, 6, 5]`, both 5 and 2 appear three times. The stretch of 5 is 8 long, but the stretch of 2 is only 3.

**Returning the count.** The copies need not sit together. In `[0, 0, 1, 0, 2, 0, 0]`, the value 0 appears 5 times, but its stretch is 7 long. The answer is 7.

### Cost

The walk does constant work for each number, on average, and the second loop does constant work for each different value. That is O(n) time. The three maps hold one entry for each different value. In the worst case every number is different, so this is O(n) space.
