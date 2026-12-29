## Test every sum by dividing it

A pair must pass two rules, and they have little to do with each other. Two numbers can be close together or far apart and still have a prime sum. So there is no simple order in which the good pairs stand together.

Start by checking every pair. The XOR rule is one operation and one comparison. The prime rule needs more: look for a number that divides the sum evenly.

We only need to try divisors up to the square root of the sum. If a number splits into two factors, the smaller one is never past the square root.

The picture below walks the fourth example, one pair at a time. Watch the sum 13, which turns up twice.

<figure data-figure="divide"></figure>

This is correct, since no pair is skipped. But both times 13 came up, the division started again from 2.

The largest inputs have 2,000 numbers, which make about 2 million pairs. On one large input, with sums up to 1,998, the pairs need almost 14 million divisions between them. That is O(n² × √S) time, where S is the largest sum, and O(1) space.

## Check every pair with a prime table

No value is above 1,000, so no sum is above 2,000. Two million pairs keep asking about the same 2,001 numbers. So answer the prime question once for each possible sum, before looking at any pair.

Dividing each of them would work, but crossing out is quicker. Start with every number from 2 up standing. Walk up from 2. A number still standing is prime, so cross out its multiples. This is the Sieve of Eratosthenes, and the picture below shows it on a small range.

<figure data-figure="cross-out"></figure>

Crossing out can start at the prime times itself. Any smaller multiple has a smaller prime factor, so it is already gone. This is also why the walk can stop at the square root of 2,000.

Now visit the same pairs again. The picture below puts the table on top. Watch the second 13: one look answers it.

<figure data-figure="lookup"></figure>

### Why it's correct

The two loops take `j` from `i + 1` on, so each pair of positions is met exactly once. Two equal values at different positions are a pair like any other. The table is right for every sum from 0 to 2,000, so each pair is judged by exactly the two rules.

Two small slips break it:

- **The limit is strict.** With `nums = [1, 4]` and `k = 5`, the XOR is exactly 5. The answer is 0, but `<=` returns 1.
- **1 is not prime.** Nothing crosses it out, so the code must do it by hand. Forget it, and 1 + 0 counts as a prime sum.

In C++ and JavaScript, write `(nums[i] ^ nums[j]) < k` with the brackets. Without them, `nums[j] < k` is worked out first.

### Cost

The table takes about 3,000 crossings, once. Then each of the n(n − 1)/2 pairs costs one XOR and at most one lookup. That is O(n²) time, about 2 million cheap steps at the largest size. The table has 2,001 entries however long the list is, so the extra space is O(1).
