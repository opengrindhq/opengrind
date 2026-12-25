## Count from scratch for each value

You can't tell whether a value is lucky until you know its exact count.

The simplest way is to count on demand. Take each value in turn, read the whole array, and count its copies. If the count equals the value, the value is lucky. Keep the largest lucky value in `best`, which starts at -1. If nothing is lucky, -1 is returned unchanged.

The picture below walks `arr = [4, 4, 4, 4, 4, 1]`. Watch the rows that say the same thing.

<figure data-figure="count-again"></figure>

It is correct, but five of the six rows count the same value. The code does skip a value that can't beat `best`. That doesn't help here, because 4 is never lucky.

In the worst case, every one of the n positions costs n reads. That is O(n²) time and O(1) space. With 500 values it is at most 250,000 reads, which is still fast.

## One pass over the array, then one comparison for each value

A value's count is the same whichever copy you start from. So each count only has to be found once.

Read the array once and keep a count for each different value. When you meet a value, add 1 to its count. The counts sit in a hash map, a table that finds an entry by its key. Here the key is the value and the entry is its count.

The picture below runs this on the first example, `arr = [7, 4, 4, 4, 4, 1]`. Each value has as many grey cells as the copies it needs. Watch the row of 4 fill up.

<figure data-figure="count-once"></figure>

Then go through the counts. Each value takes one comparison: is it equal to its count? Keep the largest that is.

<figure data-figure="compare"></figure>

### Why it is correct

Every copy adds 1 to its own value's count and to no other. So when the array ends, each count is exact, and the comparison is the rule itself. Every different value is compared once, so the largest lucky one can't be missed. The order of the comparisons doesn't matter, because `best` only ever goes up.

### The near misses

Call a value lucky only after the array ends, and only when its count is equal, not "at least". The picture below shows what a fifth copy of 4 does.

<figure data-figure="one-too-many"></figure>

"It repeats, so it is lucky" fails in the same way. In `[3, 3, 3, 3]` the value 3 repeats, but four copies are one too many, so the answer is -1.

Stopping at the first lucky value fails too. In `[2, 3, 3, 3, 2]` both 2 and 3 are lucky, and 2 comes first. The answer is 3.

### Cost

The first pass reads n values. The second makes one comparison for each different value, and there are at most n of those. Reading or changing a count takes constant time on average, so the total is O(n) time. The hash map holds one count for each different value, so it is O(n) space. We spend that memory to avoid counting anything twice.
