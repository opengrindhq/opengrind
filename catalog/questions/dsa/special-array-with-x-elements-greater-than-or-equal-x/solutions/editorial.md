## Try every x

The number `x` plays two parts in its own rule. It is the bar a value must reach, and it is also how many values must reach it. So we can't read the answer off the list.

Checking one `x` is easy: count the values that are at least `x`, and see if the count is `x`. Which ones should we try? With `n` values, `x` can't be more than `n`, because a larger `x` would need more values than there are.

So try `n` first, then one less each time. The picture below does this for `nums = [4, 0, 9, 1, 4, 2]`. Watch the orange line drop until the number of blue columns equals its height.

<figure data-figure="try-each"></figure>

This is correct, because no possible `x` is skipped. Note that the answer, 3, is not in the list. A search that tries only the values in the list would miss it.

But every try reads the whole list again. There can be `n + 1` tries, so it takes O(n²) time. It keeps only a count, so it takes O(1) space.

## Count into buckets

Most of that counting is repeated. A value that is at least 5 is also at least 4, so when `x` drops by one, everything counted so far still counts. The only new values are those equal to `x`.

So we need to know how many values there are of each size. Make one bucket for each size from 0 to `n`, and count the values into them.

A value above `n` has no bucket of its own. It doesn't need one: it is at least `x` for every `x` we try, and so is the value `n`. Count it in bucket `n`. In the picture below, watch where 9 goes.

<figure data-figure="fill"></figure>

Using a value as a position like this is the idea behind counting sort.

Now walk `x` down from `n`, adding bucket `x` to a running total. The total is how many values are at least `x`. Stop when it equals `x`.

<figure data-figure="walk-down"></figure>

The same tries fail and pass as before. This time each one reads a single bucket, not the whole list.

### When nothing matches

The first example, `[1, 6, 2, 9]`, has no answer. In the picture below, the line is `x` and the columns are the total. Watch the total go past `x` without ever being equal.

<figure data-figure="no-match"></figure>

This picture also shows why a list has at most one answer. As we walk, `x` falls by one each time, and the total stays the same or grows. Once they are equal, the next `x` is smaller than the total, and the gap only grows.

### The traps

The total must equal `x`, not just reach it. On `[1, 6, 2, 9]`, stopping at "`x` or more" returns 2, but three values are at least 2.

The last bucket must be `n`, not `n - 1`. On `nums = [4, 4, 4, 4]`, a last bucket of 3 never tries 4, and the program returns -1. The right answer is 4.

### Cost

Filling the buckets reads each value once. The walk reads at most `n + 1` buckets. Together that is O(n) time. The buckets take O(n) space.
