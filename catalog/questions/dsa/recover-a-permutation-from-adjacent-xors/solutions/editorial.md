## Try every first value

Each value of `encoded` ties two neighbours of `perm` together. But we know neither of them, so there is no place to start.

Suppose we did know the first value. XOR has two useful facts:

- A value XORed with itself is 0.
- A value XORed with 0 stays as it is.

So if `perm[0] ^ perm[1] = encoded[0]`, XOR both sides with `perm[0]`. The two copies of `perm[0]` cancel, and `perm[1] = perm[0] ^ encoded[0]`. The next value follows in the same way, and so on to the end.

One missing number stands between us and the whole list. It is a number from 1 to `n`, so try them all. Rebuild the list from each guess, and keep the one that holds every number from 1 to `n`. The picture below does this on the first example.

<figure data-figure="every-start"></figure>

A wrong guess is off from the right one by some XOR, and every later value is off by that same XOR. So the values in a row never repeat. Could they still be exactly the numbers from 1 to `n`? Then XOR with that same amount would match those numbers up in pairs, with none left over. But `n` is odd, so one would be left over. A wrong list therefore always gives itself away with a red value.

There are up to `n` guesses. Each one rebuilds `n` values and sorts them to check. That is O(n² log n) time and O(n) space. For 99,999 values, rebuilding alone takes about 10 billion steps, which is too slow.

## XOR the total and the odd-index values

Can we get the first value without guessing? We haven't yet used the best clue: `perm` holds each number from 1 to `n` exactly once.

XOR gives the same result in any order. So `1 ^ 2 ^ ... ^ n` is the XOR of all of `perm`, even though we don't know its order. Call it `total`.

If we also had the XOR of every value except the first, the two would differ by just that first value. And `encoded` can give us that. `encoded[1]` is `perm[1] ^ perm[2]`, and `encoded[3]` is `perm[3] ^ perm[4]`. The odd positions of `encoded` cover the rest of `perm` in pairs, with no overlap. Call their XOR `odd`.

In the picture below, watch the row `odd` fill, two boxes at a time. The first column is the only one it never reaches.

<figure data-figure="leftover"></figure>

So `first = total ^ odd`. Now walk along `encoded` once, as before, but with the right first value from the start.

<figure data-figure="walk"></figure>

### Why it's correct

`perm` has an odd number of values. Take the first away and an even number is left, so they split exactly into pairs. Each of those values is in `total` once and in `odd` once, and cancels. Only the first value is left, so it is never a guess. Each later value then has just one choice.

With an even `n`, this would fail. The pairs would leave out both the first value and the last.

### Two near misses

There is a shortcut for `total` that depends on the remainder of `n` divided by 4. When `n` is odd, the total is 1 for remainder 1 and 0 for remainder 3. It is easy to mix up the cases and use `n` for remainder 1. The picture below runs that mistake on `encoded = [6, 2, 3, 6]`, the test `trap-five-start`.

<figure data-figure="wrong-total"></figure>

The other near miss uses the even positions of `encoded`. Those pairs cover every value except the last. On the first example that code starts its list with 5, the last value of `perm`, instead of 4.

### Cost

One loop builds `total`, one builds `odd`, and one fills in the list. Each takes at most `n` steps, so the time is O(n). The answer takes O(n) space, and the extra space is O(1).
