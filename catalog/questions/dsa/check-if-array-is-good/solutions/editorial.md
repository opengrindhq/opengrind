## Count each value

The question never gives you `n`. Until you know it, you can't say which values belong in the list.

The list itself tells you. In a good list `n` is the largest value, so take the maximum. Now everything a good list needs is fixed: 1 to `n - 1` once each, and `n` twice. That makes `n + 1` values.

The simplest check goes through the values from 1 to `n`. For each one, it reads the whole list and counts the copies. That is correct, but it reads the list `n` times, which is O(n²). At the limit of 100 values that is about 10,000 reads, so it is still quick.

Those reads repeat the same work. **One pass can count every value at once, because each number tells you which count to raise.**

1. Find the largest value `n`. If the list doesn't have `n + 1` values, return false.
2. Read the list once. For each number `x`, add 1 to `counts[x]`.
3. Compare. Each value from 1 to `n - 1` needs a count of 1, and `n` needs a count of 2.

The picture below runs this on `[4, 2, 1, 4, 3]`. Watch the two lower rows: the answer is true only when every pair matches.

<figure data-figure="count-then-check"></figure>

### Why it is correct

No number in the list is above `n`, because `n` is the largest. None is below 1, by the constraints. So every number raises one of the counts from 1 to `n`, and no stray value can hide. If all those counts match, the list holds exactly what a good list holds.

No other `n` could work either. A good list always has its own `n` as the largest value.

### Two ways to go wrong

- **Checking only the length.** In `[1, 1, 1, 3]` the largest value is 3 and there are 4 values, so the length is right. But 1 is there three times and 2 is missing. The picture below shows the counts catching it.
- **Forgetting the second copy of `n`.** Comparing the sorted list with 1 to `n`, once each, says false for every good list. `[1, 2, 2]` in any order is good, and so is `[1, 1]`.

<figure data-figure="right-length-only"></figure>

The smallest lists follow the same rule. `[1, 1]` is good with `n = 1`: nothing lies below 1, so only the count of 1 is checked. `[1]` is not good, because it needs a second 1.

### Cost

There is one pass to find the largest value, one to count and one to compare. So the time is O(n). `counts` has `n + 1` boxes, so the space is O(n).

The length check keeps that small. For `[1, 200]` it answers false before any counts are made, so we never build 201 boxes for two numbers. Once it passes, `n` is one less than the length of the list.

Keeping one count for each value is called frequency counting.
