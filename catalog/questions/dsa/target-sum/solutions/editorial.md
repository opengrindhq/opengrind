## Try every sign pattern

One sign never tells you whether you are on course. A number added now can be cancelled by a later one. So the simplest way is to try both signs for every number and check the total at the end.

Walk through the list with a running total. At each number, count the patterns that start with a plus, then those that start with a minus, and add the two counts. When no number is left, a total equal to the target counts 1, and any other total counts 0.

The picture below walks the first example, `nums = [2, 3, 1]` with target 0. Each step adds the counts of the two boxes under the purple one.

<figure data-figure="signs"></figure>

This is correct, because every pattern gets its own box in the bottom row. It is also slow for the same reason. With `n` numbers there are 2^n patterns, so the time is O(2^n). The recursion is `n` calls deep, so the space is O(n). Twenty numbers make about a million patterns, which still runs, but each extra number doubles the work.

## Count the plus side

A pattern splits the numbers into two sides. Call the total of the plus side P and the total of the minus side N. Every number is on one side, so P + N is the total of the whole list. The signed total is P − N, and it must be the target.

Add those two facts and N drops out: 2P = total + target. So P is the same for every pattern that works. The picture below shows this on the fourth example, `nums = [1, 1, 2]` with target 2.

<figure data-figure="split"></figure>

The signs are gone. We now count the ways to pick numbers that add up to P. This is known as counting subset sums.

Two checks come first. If total + target is odd, no P works, so the answer is 0. The same holds when the target is further from zero than the total. On `nums = [1, 2]` with target 0, rounding P down to 1 would wrongly find one way.

Now keep one box for each total from 0 to P. Box `s` holds how many ways the numbers seen so far make `s`. For a new number `x`, there are two kinds of way to make `s`:

- `x` is on the minus side, so the earlier numbers make `s`.
- `x` is on the plus side, so the earlier numbers make `s - x`.

So box `s` becomes box `s` plus box `s - x`. This is dynamic programming: each count is built from smaller counts already worked out.

Step through the picture. The blue box is `s - x`, and its count goes into the purple box. Watch the second 1 read box 1 before it writes there.

<figure data-figure="boxes"></figure>

### Why right to left

Each box must read counts from before `x` came in. Going from P down, box `s - x` is to the left, so it has not been updated yet. Going up, it would already include `x`, and `x` could be used twice. A number larger than P visits no box, because it can only go on the minus side.

### Zeros count twice

A zero can take either sign, and those are two different patterns. The picture below runs `nums = [0, 0, 1]` with target 1. For a zero, box `s - x` is box `s` itself, so every count doubles.

<figure data-figure="zeros"></figure>

The same line of code handles it. Skipping zeros as harmless returns 1 here, but the answer is 4.

### Cost

Each number visits at most P + 1 boxes, and P is never more than the total of the list. That is O(n · sum) time and O(sum) space. Here the total is at most 1,000, so 20 numbers take about 20,000 small steps instead of a million patterns.
