## Try every length, longest first

A string that divides both must fill each one exactly. We don't know how long it is, or whether there is one at all.

We do know where to look. Any string that divides both also starts both. So it is the first `k` letters of `str1`, for some `k` no larger than the shorter length.

Try each `k`, from the longest down. If `k` doesn't divide both lengths, whole copies leave letters over, and we move on. Otherwise, repeat the piece and compare it with both strings.

The picture below runs this on the first example. Watch the letters left over in red.

<figure data-figure="every-length"></figure>

The first length that works is the longest, so the answer is right.

There are up to min(n, m) lengths, for strings of `n` and `m` letters. Each try costs at most O(n + m), so the time is at most O(min(n, m) · (n + m)). The rebuilt strings take O(n + m) space.

This passes, but it searches length by length and may read the same letters many times. One comparison and a little arithmetic can replace the search.

## Join both ways, then take the gcd of the lengths

There are two questions here. Does any string divide both? If so, how long is the longest?

### Does any string divide both?

Suppose `piece` divides both. Then `str1 + str2` is `piece` over and over, and so is `str2 + str1`. They have the same length, so they are the same text.

So join the strings in both orders and compare.

<figure data-figure="orders-match"></figure>

If the orders differ, nothing divides both, and we return an empty string. A shared start is not enough. For `str1 = "ABAB"` and `str2 = "ABA"` it gives `ABA`, but no number of copies of `ABA` makes `ABAB`. The picture below shows that shortcut going wrong, with the two orders under it.

<figure data-figure="shared-start"></figure>

### How long is the longest?

Now suppose the orders match. Both joined strings begin at the same place, so the shorter string is the start of the longer one. Cut it off the front.

Any string that fills both pieces also fills what is left. So the cut loses no possible answer. Keep cutting the longer piece with the shorter one until nothing is left over.

<figure data-figure="cut-down"></figure>

The piece that remains is the answer. Its length is the greatest common divisor (gcd) of the two lengths, the largest number that divides both. Cutting this way is Euclid's algorithm: replace `a, b` with `b, a % b` until `b` is 0.

The code never cuts a string. It works on the lengths alone, then returns that many letters from the start of `str1`. If `str1` is the shorter string, the first pass only swaps the two lengths.

### Why it's correct

A cut also keeps the match. Say `str1` is `str2 + rest`. The two orders are `str2 + rest + str2` and `str2 + str2 + rest`. Drop the first `str2` from each, and `rest` and `str2` still match in both orders.

So every cut is as safe as the first. The last piece fills everything that was cut, so it divides both strings. Anything longer would have to fill that last piece, and it can't.

The comparison can't be skipped. `ABCABC` and `ABDABD` both have 6 letters, so the gcd is 6. But the strings differ, and the answer is empty.

### Cost

Joining and comparing reads every letter a fixed number of times, so it takes O(n + m) time. The gcd loop adds only O(log min(n, m)) steps. The two joined strings take O(n + m) space.
