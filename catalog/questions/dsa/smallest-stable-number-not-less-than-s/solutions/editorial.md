## Try every prefix in order

The answer must repeat, and it must not fall below `digits`. Those two rules pull on the same few digits, because the first `k` digits decide all the others.

Call those first `k` digits the prefix. Each prefix makes exactly one stable string of length `n`: copy it over and over, and cut it off at `n`. A larger prefix makes a larger string, because they already differ inside the first `k` digits.

So go through the prefixes from the smallest up, and stop at the first copy that is at least `digits`. The picture below does this for `574` with `k = 1`. Watch which digit makes each copy too small.

<figure data-figure="every-prefix"></figure>

This is correct, but there can be up to `10^k` prefixes to try, and each costs O(n) to copy and compare. With `k = 20` that would never finish.

The picture also shows how little of it is needed. Prefixes 1 to 4 fail at their first digit. Prefix 6 wins at its first digit. Only prefix 5, the input's own, needs a closer look.

## Repeat the prefix, bump it once if needed

That holds for any `k`. Compare a prefix with the input's own first `k` digits:

- A smaller prefix puts the copy below `digits` from the start, so it can't be the answer.
- An equal prefix ties for `k` digits, and the digits after that decide.
- A larger prefix puts the copy above `digits`, whatever comes after.

**So only two prefixes matter: the input's own, and the one right after it.**

### The input's own prefix

Copy the first `k` digits out to length `n` and compare with `digits` from the left. The first position that differs decides. The picture below compares the copy `3838` with `3825`.

<figure data-figure="compare"></figure>

If no position differs, the input is already stable, and the copy is the answer too. Asking for a copy that is strictly larger breaks this. On the test `equal-stable`, it turns `5252` into 5353.

### The next prefix

When the copy is too small, add one to the prefix and copy again. The picture below does this for `3859`.

<figure data-figure="next-prefix"></figure>

The new copy needs no check. Its prefix is larger than the input's, so the whole string is larger. It is also the smallest one left, because no prefix lies between the two.

### Carrying past a nine

The prefix can have 100,000 digits, far too many for an ordinary integer. So add one digit by digit, as on paper. A 9 becomes 0 and carries one to its left, as the picture below shows for `4999` with `k = 3`.

<figure data-figure="carry"></figure>

The test `bump-with-carry` catches code that raises only the last digit. It turns 499 into 490 and returns 4904, which is below the input.

The carry always finds a digit below 9. If the whole prefix were nines, its copy would be all nines. No string of that length is larger, so the copy would have been returned already.

### Cost

Copying takes O(n), comparing takes O(n), and adding one touches at most `k` digits. So the time is O(n). The copy itself is `n` digits long, so the space is O(n).
