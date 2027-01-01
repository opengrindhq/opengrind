## Count again for every pair

A pair is only two digits wide, but you can't judge it by looking at it. Each digit must appear in the whole string as many times as its value. Say a digit **fits** when it does.

The plain way follows the rule word for word. Take the pairs from the left. For each one, read the whole string and count its two digits. Return the first pair whose digits are different and both fit.

The picture below runs this on the fourth example. Blue marks the copies of the left digit, and purple the copies of the right one.

<figure data-figure="count-again"></figure>

It is correct, because every pair gets the full test, in order. But look at the first two pairs, `35` and `53`. They hold the same two digits, and we counted both digits twice.

A string of `n` digits has `n - 1` pairs, and each one reads all `n` digits. That is O(n²) time and O(1) space. For 100 digits, it is up to 9,900 reads.

## Count each digit, then scan the pairs

A digit's count never depends on which pair we are looking at. So count every digit once, before trying any pair.

There are only nine possible digits, so a list of ten counts is enough. `counts[d]` holds how many times the digit `d` appears, and slot 0 stays unused.

Then take the pairs from the left. Each needs three checks: the digits differ, the left one fits, and the right one fits. Each count is one lookup in the list.

In the picture below, watch the colours of the counts. A count turns blue when it equals its digit, which means the digit fits. Only after the last digit is read are the colours final. Then the pairs are crossed out from the left until one passes.

<figure data-figure="count-then-look"></figure>

### Why it is correct

The first pass finishes before any pair is tried, so every lookup gives the count for the whole string. The pairs are tried from the left, and we stop at the first that passes. Every pair before it has failed a check, so none of them could be the answer.

Counting and choosing in one pass breaks this. On `1333`, the pair `13` comes first, but only one `3` has been read by then. The `3` seems not to fit, and the answer `13` is missed.

### Two equal digits

A digit that fits often sits next to a copy of itself. On `2243`, the digit `2` appears twice, so it fits, and the pair `22` passes both count checks. Only the check that the digits differ rejects it. No other pair is valid either, so the answer is an empty string.

<figure data-figure="none-valid"></figure>

### Cost

The first pass reads `n` digits. The second tries at most `n - 1` pairs, with constant work for each. Together that is O(n) time. The list always has ten slots, however long the string is, so the space is O(1).
