## Try every subsequence

Two things must come out right at once: the alternating sum and the product. The sign of a number isn't fixed either. It depends on how many numbers were taken before it.

The simplest way is to build every subsequence, one number at a time. Carry three things along: the sum so far, the product so far, and the sign of the next number. Whenever the sum is `k` and the product fits the limit, keep the larger product.

The picture below does this on the second example. Each box is one subsequence, and each line adds or subtracts one more number. Watch for two boxes that say the same.

<figure data-figure="every-pick"></figure>

It is correct, because no subsequence is skipped. But each number can be taken or left, so `n` numbers give 2ⁿ − 1 subsequences. That is O(2ⁿ) time, hopeless for 150 numbers. The recursion goes at most `n` deep, so it uses O(n) space.

One detail matters in C++ and Java. The product of 150 numbers overflows, so any product over the limit is stored as `limit + 1`.

## Track products and reachable sums

Two subsequences took a different 1, yet had the same sum, the same product and the same next sign. Any later number changes both alike. So we need to remember that state once, not how we got there.

There are few states. Products come from numbers up to 12, and fewer than 400 different products fit under 5000. Sums stay between −1800 and 1800.

So keep a row of sums for each product, in two grids: one for odd lengths and one for even. Now read the numbers in order. Reading `v` after an even length adds it, so every sum in the row moves `v` to the right. After an odd length it moves `v` to the left. The product becomes `p × v`, which says which row of the other grid it lands in. The old row stays, because `v` may also be skipped.

The picture below runs this on `nums = [2, 1, 2, 0]` with `k = 3` and `limit = 3`. Watch where each row lands, and watch the last row, for products over the limit.

<figure data-figure="sliding-rows"></figure>

Each row is stored as one big number, with a bit for each sum. This is called a bitset. Sliding every sum in a row is then a single shift of the bits. Solving a problem from small remembered states like this is dynamic programming.

### Why nothing is missed

Every subsequence is its last number added to a shorter one, or that number alone. Both cases are handled when that number is read, so every reachable sum gets its bit. New rows are collected apart and merged at the end of the pass, so a number never follows itself.

The trap is the last row. A product over the limit looks finished, because numbers of 1 or more never shrink it. But a 0 later makes it 0, which is allowed. In the picture, `2 − 1 + 2` has the right sum but product 4. Only the 0 after it gives the answer 0. Code that drops the row returns −1.

### Cost

Call the number of different products `P` and the number of possible sums `S`. Each of the `n` numbers moves at most `2 × P` rows. A computer shifts `w` bits at a time, often 64, so one row takes `S / w` steps. That is O(n × P × S / w) time, about 7 million small steps at the largest input. The rows take O(P × S / w) space.
