## Try every group of four positions

A group needs four positions, and three comparisons tie their values together. We can't tell from one value alone whether it belongs to a group.

The simplest way is to check them all. Use four loops, one for each position, and count a group when `first < third < second < last`.

The picture below does this on the first example. Each step takes one first value and checks every group that starts with it.

<figure data-figure="every-group"></figure>

It is correct, because no group is skipped. But 4,000 positions make more than 10 trillion groups. That is O(n⁴) time and O(1) space, far too slow. We need to count many groups at once.

## Fix the middle pair and multiply the outer choices

Look at the two middle positions, `j` and `k`. Their values are the second and third of the group, and the second must be the higher one.

Once those two are chosen, the other two stop depending on each other:

- The first value must sit before `j` and be below the **third** value.
- The last value must sit after `k` and be above the **second** value.

The picture below takes 5 and 4 as the middle pair in `[3, 1, 5, 2, 4, 7, 6]`. The values that can be first sit in the left box, and those that can be last sit in the right box. Any one from the left goes with any one from the right, so we multiply.

<figure data-figure="one-pair"></figure>

Now do the same for every middle pair. The picture below steps through them. In the step for 5 and 2, the value 3 is outside the left box: it is below 5, but not below 2.

<figure data-figure="every-middle"></figure>

Four multiplications replace 35 checks. The pair 3 and 1, at positions 0 and 1, is skipped because nothing can come before it.

### Getting both counts quickly

Counting the dots in each box from scratch would add another loop. We can keep both counts ready instead.

**Left count.** Fix `k` and move `j` from left to right. If `nums[j]` is below the third value, add one to `smaller_before`. Otherwise `nums[j]` can be the second value, and `smaller_before` is already its left count.

**Right count.** Keep an array `above`, where `above[u]` is how many values after `k` are bigger than `u`. When `k` moves onto a value, that value is no longer after `k`. So every count for a smaller number drops by one, as the picture below shows.

<figure data-figure="after-counts"></figure>

The right count for a pair is then one lookup, `above[second]`.

### Why nothing is missed

Every group has exactly one middle pair, its own `j` and `k`. So it is counted in that pair's product and in no other.

The two comparisons are easy to mix up. On `[2, 4, 1, 3, 6, 5]`, comparing the first value with the second instead of the third gives 4. The answer is 2, because 2 is below 4 but not below 1.

### Cost

For each `k`, one loop updates `above` and one moves `j`. Each takes at most `n` steps, so the time is O(n²), about 16 million steps for 4,000 positions. The array `above` holds `n + 1` counts, so the space is O(n).

The total can pass 600 billion, so it needs a 64-bit integer.
