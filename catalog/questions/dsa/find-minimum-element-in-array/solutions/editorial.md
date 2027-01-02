## Compare each value with the others

The smallest value could be at any position, and the array gives no clue where.

But we can test any one value. It is the smallest exactly when nothing in the array is smaller than it. So take the values in turn, and look along the array for a smaller one. If there is one, this value is out. If there is none, this value is the answer.

The picture below does this on `[6, 3, 8, 5, 1, 4]`. Watch how each new row of the grid starts again from the left.

<figure data-figure="compare-each"></figure>

An equal value doesn't rule anything out. If the smallest value appears twice, both copies pass the test, and the first one is returned.

### Cost

This is correct, but each value may be compared with almost the whole array. That happens when the values only fall. The smallest is then last, and each value is compared with all the values before it. So the time is O(n²), about 5 billion comparisons for 100,000 falling values. We store two positions and the answer, so the space is O(1).

## Running minimum

The slow way forgets what it learned. In the picture, 3 had already beaten 6, but 8 was compared with 6 all the same.

One lost comparison is enough to rule a value out for good. So we only need to remember one value: the smallest so far. It has not lost to anything we have read.

Start with the first value. Then read each later value once and compare it with the smallest so far. If the new value is smaller, it takes over. Otherwise nothing changes. An equal value can be forgotten too, since keeping it would give the same answer.

The picture below runs this on the same array. Watch the crosses: each step adds exactly one.

<figure data-figure="one-pass"></figure>

The first way made 16 comparisons here. This one makes 5. The value we carry along is called a running minimum.

### Why it's correct

After each step, the value we keep is the smallest of all the values read. This is true at the start, when we have read one value. A new value either is smaller and takes over, or isn't and changes nothing. So it stays true, and at the end we have read the whole array.

### The near-misses

**Starting at zero.** Writing `low = 0` looks harmless, but zero may not be in the array. On `[7, 2, 9, 4]` no value is below zero, so that version returns 0. The answer is 2. Starting from the first value avoids this, because what we keep is always a real value.

**Stopping one early.** The loop must reach the last position. On `[4, 6, 8, 1]`, a loop that stops before it returns 4, but the answer is 1.

### Cost

Each value after the first is compared once, so the time is O(n). No method can do better, because a value it never read could be the smallest. We keep one value and one position however long the array is, so the space is O(1).
