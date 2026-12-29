## Count every subarray, then sort

We want one number, the middle of a list. But the list has a count for every subarray, and it isn't given to us.

The simplest way is to build it. Fix a start and stretch the end to the right, keeping a set of the values met. The size of the set is the count. Then sort all the counts and read the middle.

The picture below does this on the second example, `[3, 1, 3, 2, 1]`. Each step fills one row of the grid.

<figure data-figure="list-every-count"></figure>

An array of `n` numbers has `n(n + 1) / 2` subarrays. With an even number of counts there are two middle entries, and we want the smaller. Counting from 1, that is place `(n(n + 1) / 2 - 1) / 2 + 1`, with the division rounded down. Reading one place later returns 2 on the first example, but the answer is 1.

This is correct, but 100,000 numbers make about 5 billion counts. It takes O(n² log n) time and O(n²) space, all to read one entry.

## Binary search on the value, sliding window to count

Turn the question around. Guess a value `mid`, and count the subarrays with at most `mid` different values. In the sorted list those come first. So the count tells how many places they fill, without the list.

- **The count reaches the median's place.** The answer is `mid` or lower.
- **The count falls short.** The answer is above `mid`.

A bigger guess can only add subarrays, never lose them. So one count rules out every guess on one side. Try the middle of the guesses left each time: this is binary search on the answer.

The picture below runs it on the same example. Watch how far the blue reaches, and whether it covers place 8.

<figure data-figure="guess-by-count"></figure>

The search ends on the smallest guess that reaches the place. That is the median: one less falls short, so the entry there is exactly this value.

### Counting without listing

Now we need the count for one guess, fast. Fix the end of a subarray and move its start to the right. The subarray only loses numbers, so its count of different values never grows. The starts that fit are therefore a solid stretch, from some `left` up to the end. Finding `left` is enough: `right - left + 1` starts fit.

When the end moves on, a start that had too many different values still has too many. So `left` only moves forward. The two ends form a sliding window, and `seen` holds how many of each value are inside.

The picture below counts for both guesses, one column of the grid for each step. The numbers in the grid are there for you to check; the code never works them out. Watch the 2 join in the first pass. Dropping the first 3 isn't enough, because another 3 is still inside.

<figure data-figure="count-with-window"></figure>

Every orange cell was blue before. A smaller guess never counts a new subarray, and that is why one count can rule out a whole side.

### Traps

Count "at most `mid`", not "exactly `mid`". In the second example each of 1, 2 and 3 is the exact count of five subarrays. Those numbers never reach place 8, so the search would end on 3, but the answer is 2.

When the count reaches the place, keep `mid` as a possible answer. Setting `high` to `mid - 1` returns 1 on the same example.

### Cost

In one count, `right` moves `n` times and `left` at most `n` times, so a guess costs O(n). The guesses run from 1 to the number of different values, at most `n`, so there are about log n of them. The time is O(n log n). The space is O(V), where V is the largest value, for the array `seen`.
