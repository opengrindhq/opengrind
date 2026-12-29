## Test every pair

Being divisible by `g` is easy to spot. Having a gcd of exactly `g` is harder, because two numbers can share `g` and still share something bigger.

The simplest way is to ask each pair. Take every `x` in the range with every `y`, work out the gcd, and count the ones equal to `g`.

The picture below does this for the range 2 to 4 with `g = 1`. Watch the pair of 2 and 4. Both are multiples of 1, but their gcd is 2.

<figure data-figure="test-all"></figure>

No pair is skipped, so the count is right. With `n` numbers in the range there are `n²` pairs, and each gcd takes up to O(log high) steps. That is O(n² log high) time and O(1) space. For 100,000 numbers it means 10 billion pairs, which is far too slow.

## Count multiples, then subtract the bigger gcds

First, make the problem smaller. If the gcd is `g`, both numbers are multiples of `g`. Drop the rest, and divide what stays by `g`. A gcd of `g` before is a gcd of 1 after.

The picture below does this for the range 3 to 12 with `g = 2`.

<figure data-figure="divide-out"></figure>

The new range runs from `lo` to `hi`. Here `lo` is `low / g` rounded up, and `hi` is `high / g` rounded down. We need its pairs whose gcd is 1.

Counting those directly is hard. Counting the pairs that share a divisor `d` is easy: if `count` numbers are multiples of `d`, there are `count × count` such pairs. No gcd is worked out. The number of multiples is a subtraction: `hi // d - (lo - 1) // d`.

But a pair that shares `d` may have a bigger gcd: `2d`, `3d` and so on. **If we already know how many pairs have each of those, we can take them away, and only gcd `d` is left.** So we start from the largest `d` and work down to 1.

In the picture below, watch the step for `d = 2`. Nine pairs share 2, and boxes 4 and 6 hold the two we must take away.

<figure data-figure="settle"></figure>

Box 1 ends at 12. Those are the pairs with gcd 1 in the small range, so they are the pairs with gcd 2 in the range we were given.

Adding and removing overlapping groups like this is called inclusion-exclusion.

### Why nothing is counted twice

Every pair has one gcd, so it belongs in one box. A pair that shares `d` has a gcd that is a multiple of `d`. So the `count × count` pairs split exactly into box `d` and the boxes of its bigger multiples. Those boxes are final, because we go downwards.

What we take away must be the exact counts. Suppose we subtract every pair that shares 2, every pair that shares 3, and so on up to 6. The pair (6, 6) shares 2, 3 and 6, so it is removed three times. On the example above that gives 9, not 12.

Leaving out the subtraction is the other common slip. On `low = 2, high = 4, g = 1` it returns 9, but the answer is 4.

### Cost

Let `m` be `high / g`. For each `d` we add up the boxes at `2d`, `3d` and so on, at most `m / d` of them. Over all `d` that is `m + m/2 + m/3 + …`, which is about `m log m`. So it takes O(m log m) time and O(m) space for the boxes.

The counts need 64 bits in C++ and Java. A range of 100,000 numbers has 10 billion pairs that share 1.
