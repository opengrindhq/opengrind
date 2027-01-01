## Try every pair

A choice can hold two numbers, or three, or all of them. A list of 100 numbers has far too many choices to try.

We only need the pairs. Suppose some bigger choice has an OR that ends in 0. OR puts a 1 in a place when any number has a 1 there. So every number in that choice ends in 0, and any two of them work too.

So take each pair, compute its OR, and look at the last digit. The picture below does this on `[5, 2, 9, 4, 7]`. Each step fills one cell of the grid of pairs.

<figure data-figure="every-pair"></figure>

Five pairs fail before 2 and 4 work. When no pair works, we try all of them. That is `n × (n - 1) / 2` pairs, so O(n²) time, and O(1) space. For 100 numbers it is 4,950 pairs, which is fast enough. But most pairs repeat the same fact about the same number.

## Count the even numbers

Look again at why those pairs failed. Each one had a number that ends in 1. What does one such number do to a bigger choice?

The picture below combines the whole list, one number at a time. Watch the last column of `total`.

<figure data-figure="one-stays"></figure>

The 5 puts a 1 in the last place, and nothing takes it out. So a number that ends in 1 can't be in our choice at all. A number that ends in 0 never hurts.

This means we can judge each number alone. A number that ends in 0 in binary is an even number, because every other place is worth 2, 4, 8 or more. So count the even numbers. If there are at least two, pick any two of them.

<figure data-figure="count"></figure>

The code finds the last binary digit with `x % 2`, the remainder after dividing by 2. `x & 1` gives the same digit.

### Why two, and why two is enough

Two even numbers both end in 0, so their OR ends in 0. That makes the answer true.

With fewer than two, every choice must include an odd number, because a choice needs two numbers or more. That odd number's 1 stays in the OR, so the answer is false. The picture below shows this on `[1, 3, 4, 5]`.

<figure data-figure="lone-even"></figure>

Returning true at the first even number gets this list wrong. The 4 has no partner.

Equal values are no problem. `[4, 4]` has two even numbers at two positions, so the answer is true. Count positions, not different values.

### Cost

We read each number once and do constant work on it, so this is O(n) time. We keep only the count, so it is O(1) space. We could also stop as soon as the count reaches two.
