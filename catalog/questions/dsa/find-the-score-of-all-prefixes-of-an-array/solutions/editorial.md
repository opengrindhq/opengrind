## Score each prefix from scratch

Every position in `ans` asks for a whole sum. Each part of that sum needs a largest value of its own. It looks like a lot of work for one answer, and there are `n` answers.

The simplest way follows the definition. Take one prefix, which means the values from the front up to some position. Walk it from the left and remember the largest value so far. Write down each value plus that largest value. That is the prefix's conversion array, and its sum is the score. Then start again for the next prefix.

The picture below does this for `[2, 1, 5, 3, 5]`. Row `i` of the grid is the conversion array of the values up to position `i`. Watch how much of each row was already in the row above.

<figure data-figure="every-prefix"></figure>

It is correct, but the grid holds about n²/2 numbers. For 100,000 values that is 5 billion. So the time is O(n²). The space is O(n), for the conversion array of one prefix at a time.

## Running maximum and running total

Look down any column of that grid. The number never changes. A conversion value depends only on the values up to its own position, so a longer prefix can't change it.

So each row is the row above it plus one new value. Its sum is the last score plus that one value. We never need to build the row.

The new value needs the largest value so far, and that doesn't need a new walk either. It is the larger of the last largest value and the value we just reached.

So walk the list once and keep two numbers:

1. Raise `largest` if the current value is bigger.
2. Work out `converted`, the current value plus `largest`.
3. Add it to `total`, and write `total` down as this position's answer.

These two numbers are called a running maximum and a running total. The list of totals is often called prefix sums. The picture below runs the walk on the same list. The orange boxes are the work we no longer repeat.

<figure data-figure="one-walk"></figure>

### Why it's correct

After each step, `largest` is the largest value up to this position, so `converted` is exactly the value the definition asks for. `total` has added one such value for every position so far. That is the score of this prefix.

The order of the steps matters. A value counts in its own largest value, so raise `largest` before adding. On `[2, 6, 3]`, adding first gives 6 + 2 = 8 at position 1, where the right value is 6 + 6 = 12.

### The tempting shortcut

It is shorter to find the largest value of the whole list once and add it everywhere. The picture below shows what goes wrong.

<figure data-figure="later-value"></figure>

A position must not know about a larger value that comes after it. Once one score is too big, every later score is too big as well, because each is built on the last.

### Cost

Each value takes one comparison and two additions, so the time is O(n). Beyond the answer itself we store two numbers, so the extra space is O(1).

The scores grow large. With 100,000 values of a billion each, the last one is 200 trillion. In C++ and Java, keep `total` in a 64-bit integer.
