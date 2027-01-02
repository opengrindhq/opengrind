## Walk every palindrome in order

Most numbers aren't palindromes, so stepping through numbers one by one wastes nearly all the work. We want to visit only the palindromes.

A palindrome is fixed by its first half. With 5 digits, the first three decide the last two: 103 can only become 10301. Here "first half" includes the middle digit when the length is odd.

A larger first half also makes a larger palindrome, because the leading digits count most. So if we try the first halves in order, the palindromes come out from smallest to largest.

For each query, count them as they come and stop at number `k`. If the first halves run out, the answer is -1.

The picture below walks the second example, where the length is 5 and the queries are 4 and 1. Watch the first half: it goes up by one each time.

<figure data-figure="walk"></figure>

This is correct, but each query starts again from the smallest. With 15 digits there are 90 million palindromes, and there can be 50,000 queries. For `q` queries of length `L`, the time is O(q × min(k, count) × L), where `count` is how many palindromes have that length. The space is O(q + L), for the answers and one palindrome.

## Build the k-th palindrome from its first half

The walk only ever adds one to the first half. So we can work out the `k`-th half without walking: it is the smallest half plus `k - 1`.

The smallest half is a 1 followed by zeros, such as 100. The first palindrome uses it unchanged, which is why we add `k - 1` and not `k`.

Then build the number from that half. Write the half backwards and put it after the half. For an odd length, leave out the first digit of the backwards part. That digit is the middle one, and the half already holds it.

The picture below does this for the same two queries.

<figure data-figure="copy-back"></figure>

### When there is no k-th palindrome

The first digit can be 1 to 9, and every other digit of the half can be 0 to 9. So a half with `h` digits has 9 × 10^(h - 1) possible values, and each makes one palindrome. If `k` is larger than that, the answer is -1.

The picture below runs the first example, where the length is 2. There are only nine palindromes, so all of them fit in the grid. The length is even, so the whole half is copied.

<figure data-figure="run-out"></figure>

### Why nothing is missed

Every palindrome of this length has exactly one first half, and every half makes exactly one palindrome. Both are in the same order. So the `k`-th half and the `k`-th palindrome always belong together.

Two slips break this:

- **Copying the middle digit too.** For `queries = [1]` and `intLength = 3`, the half is 10. Copying all of it back gives 1001, but the answer is 101.
- **Skipping the count check.** For `queries = [9, 10]` and `intLength = 1`, the second query has no answer. Without the check, the half becomes 10 and we return 101, which has three digits.

### Cost

Each query does one sum, then writes `L` digits. That is O(q × L) time. The space is O(q + L), for the answers and the digits of one palindrome. An answer can have 15 digits, so C++ and Java need a 64-bit integer.
