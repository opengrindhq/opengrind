## Compare every length

One letter can both start and end a string, and so can a long run. The two copies may even overlap. So checking only the outer letters doesn't settle it.

The simplest way is to try every length. Start with all the letters but one. Compare that prefix with the suffix of the same length, letter by letter. If they differ, try one letter fewer.

The picture below runs this on `abaababa`. Each row is a prefix, pushed right until it ends where the string ends. A row that agrees with the top row in every column is a happy prefix.

<figure data-figure="every-length"></figure>

The first row that agrees is `aba`. This is correct, because longer prefixes are tried first.

The cost is the trouble. There are `n - 1` lengths, and comparing one can read almost all of its letters. In a long run of `a`s ending in `b`, every length fails only at its last letter. That is O(n²) time and O(1) extra space. For 100,000 letters it means about 5 billion comparisons.

## Track the longest match as you go

Look at a row just before it fails. Some of its letters already matched. Those letters of the string are now known: they are the first letters of `s` itself. So `s` can tell us which lower row still fits, without reading them again.

That is what the table `best` holds. `best[i]` is the length of the longest happy prefix of the part of `s` that ends at position `i`.

Walk along the string once and keep `k`, the number of letters matched so far. If the next letter agrees, `k` grows by one. If it differs, `k` falls to `best[k - 1]`, the next shorter match. That one may fail on the same letter too, so keep falling until one agrees or none is left.

The picture below walks the same string over the same rows. Watch position 6. Three letters had matched, `aba`, and the next one differs. The orange entry says one of the three can be kept: the last `a` is also the first letter of `s`. The walk moves to the row that keeps it, in blue.

<figure data-figure="one-walk"></figure>

The last entry is 3, so the answer is the first 3 letters, `aba`. This table is called the prefix function, or the failure function. It is the first half of the Knuth-Morris-Pratt search, KMP for short.

### Why nothing is missed

A row between the old one and the new one would need a longer match to keep. The table holds the longest, so no such row exists. Each fall therefore skips only prefixes that can't reach the end.

Starting again from nothing is the usual mistake. On `aabaaab`, two letters have matched when the third differs. Drop both, and only one letter is matched when the final `b` arrives. That is too few for `b` to be next, so the result is empty. Keep one, and the answer is `aab`.

The match must also reach the end. In `abxxabyy`, the prefix `ab` appears again in the middle, but the string ends in `yy`. Its last entry is 0, so the answer is empty.

### Cost

Each letter raises `k` by at most one, and each fall lowers it by at least one. So there are never more falls than letters, and the walk takes O(n) time. The table takes O(n) space.
