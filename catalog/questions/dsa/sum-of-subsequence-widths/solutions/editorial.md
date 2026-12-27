## Every pair as smallest and largest

An array of `n` values has `2^n - 1` subsequences. With 100,000 values, we can't even list them. We need to add up widths without visiting each one.

A width depends only on the largest and the smallest value. The order inside doesn't matter, so we can sort the array first. From here on, a group is any choice of positions, which is all a subsequence is once order stops mattering.

Now pick two values as the ends of a group. Every value outside them in sorted order must stay out. Every value between them can be in or out, and the width stays the same. With `k` values between them, `2^k` groups share that width.

The picture below does this for `[5, 1, 8, 3]`. The grid holds all 15 groups. Each step measures one block of them at once.

<figure data-figure="every-pair"></figure>

Each group has one smallest and one largest position, so it is counted once. If values are equal, their places in the sorted order decide which comes first.

But 100,000 values make about 5 billion pairs. Each pair also works out a power of two, which takes O(log n). That is O(n² log n) time, and O(n) space for the sorted copy. It is too slow.

## Count the subsequences each value leads

A width is a subtraction, so the two ends don't have to be handled together. The sum of all widths is the sum of every group's largest value, minus the sum of every group's smallest value.

So ask one question about each value: in how many groups is it the largest? Only the values before it in sorted order may join it. Watch the count under each column in the picture below.

<figure data-figure="doubling"></figure>

The value at index `i` has `i` values before it, each in or out. It is the largest in `2^i` groups. It has `n - 1 - i` values after it, so it is the smallest in `2^(n-1-i)` groups. It adds:

`value × (2^i - 2^(n-1-i))`

The picture below walks the four values. Green groups add the value, orange groups take it away. The total dips below zero on the small values, and the large ones bring it back.

<figure data-figure="value-walk"></figure>

The pairs needed six steps on this grid. This needs four, one for each value. Counting how much each item adds to the total, instead of building every group, is called the contribution technique.

### Why it's correct

Every group is green once, for its largest value, and orange once, for its smallest. So its width goes into the total exactly once. A value on its own is both, and the two cancel to a width of 0.

The counts depend on the sorted order. On `[5, 1, 4]`, the same formula without sorting treats 5 as the largest of one group only. The total comes to -3, before any remainder, but the answer is 12.

### Keeping the numbers small

The powers grow huge, so keep each one modulo `10^9 + 7`. After that, `2^i` can look smaller than `2^(n-1-i)` even when it is really larger. In C++, Java and JavaScript, `%` keeps a minus sign. So add the modulus to the difference before taking the remainder. Python's `%` never gives a negative result for a positive modulus.

### Cost

Sorting takes O(n log n) time. Filling the powers and walking the values are one pass each, so sorting decides the total. The sorted copy and the powers take O(n) space.
