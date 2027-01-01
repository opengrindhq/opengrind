## Try every first value

You know every step, but not where the sequence begins. Once the first value is chosen, the differences fix all the others. So counting sequences means counting the first values that work.

The first value must be inside the range too. That leaves only the integers from `lower` to `upper`. The direct way is to try each one, add the differences, and stop when a value leaves the range.

The picture below does this for the second example, `differences = [-2, -2, 6]` with the range -5 to 5.

<figure data-figure="try-starts"></figure>

For `n` differences and a range of `R` integers, this is O(n × R) time and O(1) space. Here 100,000 differences and 200,001 first values make up to 20 billion additions. That is too slow.

## Track the highest and lowest points

Write out two of the sequences that fit:

- from 0: `0, -2, -4, 2`
- from 3: `3, 1, -1, 5`

Each value in the second is 3 more than the one above it. A larger first value lifts the whole sequence by the same amount. Its shape never changes, so one walk is enough.

Walk once from 0 and keep two numbers. `low` is the lowest point reached, and `high` is the highest. Both begin at 0, because the first value is part of the sequence. Watch the green band grow.

<figure data-figure="walk"></figure>

Adding each step to a total like this gives the prefix sums of the differences.

Now go back to an unknown first value, `first`. The lowest value in its sequence is `first + low`, and the highest is `first + high`. The next picture slides the walk along the range until it touches each end.

<figure data-figure="slide"></figure>

So the smallest first value that works is `lower - low`, and the largest is `upper - high`. Every integer between them works too. The count is `highest_first - lowest_first + 1`.

### Why it's correct

If the lowest and highest points of a sequence are inside the range, every value between them is too. So the two limits are enough. They are also needed: one less than `lowest_first` puts the lowest point below `lower`, and one more than `highest_first` puts the highest point above `upper`.

### Ways to get it wrong

**Leaving out the starting 0.** Take `differences = [5]` with the range 0 to 4. If `low` and `high` see only the 5, the count comes out as 5. But the two hidden values are 5 apart, and the range is only 4 wide. The answer is 0.

**Checking only the two ends.** In the second example the walk ends at 2, but it sinks to -4 on the way. Keeping only the first and last values in range gives 9, not 5.

**Returning a negative count.** When the walk is taller than the range, the two limits cross. In the third example, `lowest_first` is 0 and `highest_first` is -3, so the formula gives -2. No sequence fits, so return 0.

**Overflow.** The walk can reach 100,000 × 100,000 = 10 billion. That doesn't fit in a 32-bit integer, so C++ and Java need a 64-bit one.

### Cost

Each difference takes one addition and two comparisons, so this is O(n) time. We keep a few numbers, which is O(1) space. The width of the range no longer matters.
