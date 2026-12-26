## Factorial table

There are too many permutations to look at. Trying them all means `n!` of them, and `n` reads to check each one. That already takes too long at `n = 12`, and `n` goes up to 10^15.

But `k` is close to `n`. At least `k` fixed positions means at most `n - k` unfixed ones, and that is never more than 4. So sort the permutations by which positions are unfixed.

The picture below does this for the first example. Watch what the unfixed positions can hold.

<figure data-figure="by-unfixed"></figure>

For `m` unfixed positions there are two separate choices:

- **Which positions they are.** That is `C(n, m)` sets, the number of ways to choose `m` things from `n`, also called a binomial coefficient.
- **How their own numbers go back so that none is fixed.** Call these the no-fixed orders of `m` positions. They depend on `m` only, not on `n`.

The answer is the sum of `C(n, m)` × the no-fixed orders of `m`, for `m` from 0 to `n - k`.

The next picture finds the no-fixed orders by the same split. Watch each green number come from the ones above it.

<figure data-figure="no-fixed-orders"></figure>

These orders are called derangements. The code keeps the five counts, 1, 0, 1, 2 and 9, in a short list.

What is left is `C(n, m)`, which is `n! ÷ (m! × (n - m)!)`. The plain way is to build every factorial up to `n` first. The picture runs that on the second example.

<figure data-figure="table-sum"></figure>

The sum is right here, but the table needs O(n) time and O(n) space, and no loop gets through 10^15 entries. The table also breaks once `n` reaches 1000000007: from there every entry has remainder 0.

## Falling factorial sum

Most of that table cancels. `n! ÷ (n - m)!` is just the first `m` numbers counting down from `n`: `n × (n - 1) × …`. That product is called a falling factorial. With `m` at most 4, that is at most four numbers, however large `n` is.

The picture below adds up all five terms for `n = 10` and `k = 6`. Watch the blue numbers.

<figure data-figure="short-sum"></figure>

### Why it is correct

A permutation has exactly one set of unfixed positions. So it is counted in one term, once. The terms cover every size from 0 to `n - k`, which is every permutation with at least `k` fixed points.

### Dividing under the modulus

The product is reduced modulo 1000000007 as it grows, so `m!` may no longer divide it. For `n = 10^15` and `m = 3` the reduced product is 987012200, and dividing that by 6 leaves 2 over. Whole-number division then returns 590080192 for `k = n - 4`, not 881746870.

So multiply by the modular inverse instead: the number that gives 1 when multiplied by `m!`, modulo 1000000007. As that modulus is prime, the inverse is `m!` raised to the power 1000000005.

### Three slips

- **Counting exactly `k` fixed points.** That keeps the last term only. For `n = 6` and `k = 4` it gives 15, not 16: the permutation with all six fixed is lost.
- **Stopping at 3 unfixed positions.** For `n = 10` and `k = 6` it gives 286, not 2176.
- **Returning 0 when `k = n`.** One permutation fixes every position, so the answer is 1.

### Cost

There are at most five terms, each with at most four factors and one inverse of about 30 squarings. None of that grows with `n`, so the time is O(1). A few numbers are kept, so the space is O(1).
