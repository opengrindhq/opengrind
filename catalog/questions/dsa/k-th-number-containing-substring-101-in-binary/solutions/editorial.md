## Scan in order

Checking one number is easy on paper: write it in binary and look for `101`. In code we need a way to look at three digits at a time, and a way to know when we have reached the `k`-th.

### The plain way

Write every number from `l` to `r` in binary and search each one for `101`. Put the special ones in a list, and take the `k`-th. That works, but it always checks the whole range, and the list can hold over 40,000 numbers.

### Check one number

A number contains `101` when some three digits side by side are 1, 0 and 1. So slide a window of three digits over it. Shifting `x` right by `i` places drops the last `i` digits. Then `& 7` keeps the last three of what is left. As a number, `101` is 5, so we compare with 5.

The picture below checks four numbers. Watch 12: it is the only one where every window has to be read.

<figure data-figure="windows"></figure>

The windows near the front run past the first digit and read zeros there. That is harmless, because `101` starts with a 1.

### Count until the k-th

Go through the numbers from the smallest up, and count the special ones. We don't need the list: when the count reaches `k`, the number we are on is the answer.

<figure data-figure="scan"></figure>

If the numbers run out first, the range has fewer than `k` special numbers, so return `-1`. In the range 24 to 25, the digits are `11000` and `11001`. Neither has `101`, so even `k` = 1 gives `-1`.

### Why it's correct

Every window of three neighbouring digits is compared, up to the first match. So the check never misses a `101` and never invents one. Numbers are met in increasing order. When the count reaches `k`, exactly `k - 1` smaller special numbers came before.

### A shortcut that fails

It is tempting to test `(x & 5) == 5` once, since 5 is `101`. That asks whether two digits are 1, and says nothing about the digit between them. It also reads only the last three digits. The picture below runs it on the same range.

<figure data-figure="mask"></figure>

The smallest number that fools it is 7. Its digits are `111`, with no `101`, but both outer digits are 1. Compare all three digits, in every window.

### Cost

A number up to 50,000 has at most 16 binary digits, so it takes at most 16 windows. The range holds at most 50,000 numbers. That is at most 800,000 small checks, which fits the limit easily.

In general the time is O((r - l + 1) log r): each number in the range costs one window per digit. The space is O(1), for a count and a window. Against the plain way, we save the list and everything after the `k`-th. When there is no `k`-th, we still check the whole range.
