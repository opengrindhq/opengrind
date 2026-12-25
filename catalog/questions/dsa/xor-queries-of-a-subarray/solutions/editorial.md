## XOR each range directly

One range is easy: walk from `left` to `right` and XOR the values together. The hard part is that thousands of ranges are asked of the same list, and they overlap.

XOR, written `^`, compares two numbers digit by digit in binary. Each digit of the result is 1 where the two digits differ, and 0 where they match.

The simplest way starts again for every query. Begin at 0, then XOR in each value of the range.

The picture below runs the fourth example, one query per step. Look for columns with more than one blue cell: those values were read again.

<figure data-figure="every-range"></figure>

It is correct, because each query reads exactly its own range. But one query can read all `n` values. With 30,000 values and 30,000 queries, that is up to 900 million steps. The time is O(n × q), where `q` is the number of queries. Apart from the answers, it needs O(1) space.

## Prefix XOR, then combine two prefixes

The list never changes, so an XOR worked out once stays right. Let `prefix[i]` be the XOR of every value before position `i`. Nothing comes before position 0, so `prefix[0]` is 0. Each later entry is the one before it with one more value XORed in.

<figure data-figure="build"></figure>

Now take a query. `prefix[right + 1]` covers the range we want, but also every value before `left`. We need a way to remove that extra part.

XOR can undo itself. A 1 in a value flips a digit, and the same value again flips it back. The picture below XORs in 9 twice, on the second example.

<figure data-figure="flip-back"></figure>

The order of XORs doesn't matter either, so the two copies cancel even with other values between them. The extra part has a stored entry of its own, `prefix[left]`. XOR it in, and every value before `left` is there twice:

`answer = prefix[right + 1] ^ prefix[left]`

The picture below answers the four queries of the fourth example this way. Watch the crossed-out values: they are in both entries.

<figure data-figure="cancel"></figure>

These stored entries are called prefix XORs. They work like prefix sums, with XOR doing both the adding and the taking away.

### Why it's correct

Every value before `left` is in both entries, so it cancels. Every value from `left` to `right` is only in the first, so it stays. Values after `right` are in neither.

Three slips break it:

- **Carrying over sums.** Stored sums, subtracted, give the sum of a range. On `[1, 3]` that is 4, but 1 XOR 3 is 2.
- **Leaving the front in.** `prefix[right + 1]` alone is right only when the values before `left` XOR to 0. On `[2, 3, 5, 9]`, the query `[1, 2]` would give 4 instead of 6.
- **Stopping short.** `prefix[right]` ends just before `right`, so it misses the last value. On `[6, 1, 2]`, the query `[0, 2]` would give 7 instead of 5.

### Cost

Filling the entries takes one pass, and each query reads two of them. The time is O(n + q). The entries take O(n) space, one more than the list has values.
