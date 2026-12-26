## Check the banned list each time

Any allowed number adds one to the count, but some use up far more of `max_sum`. The question is which ones to pick.

The brute force tries every group of allowed numbers and keeps the largest group that fits. Each number is either in or out, so 20 numbers already give about a million groups.

A quicker idea is to pick from `n` down. The picture below runs it with `banned = [2, 5]`, `n = 6` and `max_sum = 9`. Watch how many cells one number fills.

<figure data-figure="largest-first"></figure>

It stops with one number. Carrying on would add only the 3, which makes two. So walk the other way, from 1 up. Skip a banned number, pick each other number while it fits, and stop at the first that doesn't.

<figure data-figure="lowest-first"></figure>

Now the same nine cells hold three numbers.

### Why no other choice wins

Compare groups of the same size. The three lowest allowed numbers have the smallest total of any three, and the four lowest have the smallest total of any four.

Here the four lowest are 1, 3, 4 and 6. They add up to 14, which is over 9. So every group of four is over 9 too, and 3 is the most.

Making the best-looking choice each time, and never undoing it, is called a **greedy** algorithm.

### Cost

The walk visits each number once, but it also asks "is `x` banned?" each time. With a plain list, the answer comes from comparing `x` with the entries one by one. The picture below counts those comparisons.

<figure data-figure="list-check"></figure>

For `m` banned entries, that is O(n × m) time. With 10,000 of each, it can reach about 100 million comparisons. The extra space is O(1).

## Walk up and skip banned numbers

The walk is already right. Only the banned check is slow, because it searches the same list again for every number.

So put the banned numbers in a **hash set** once, before the walk. A set answers "is `x` in here?" in about one step, however many numbers it holds. In the picture below, the grid of comparisons is now one row.

<figure data-figure="set-check"></figure>

The picks, the count and the reason it is correct are the same as before. Repeats in `banned` collapse into one entry, and numbers above `n` are never asked about.

### The traps

- **Stopping at a banned number.** It only removes itself. With `banned = [2]`, `n = 5` and `max_sum = 100`, stopping at 2 gives 1, but the answer is 4.
- **Turning away an exact fit.** A total equal to `max_sum` is allowed. With `n = 5`, `max_sum = 15` and only 100 banned, all five numbers fit.
- **Forgetting the end of the range.** The walk must also stop at `n`, however much of `max_sum` is left.

### Cost

Building the set reads `m` entries, and the walk makes at most `n` lookups. That is O(n + m) time, about 20,000 steps at the limits. The set takes O(m) space.
