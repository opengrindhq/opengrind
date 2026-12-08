## Scan every word on each call

Keep the words in a list. On each call, go through all of them in order. For each word, check that it starts with the prefix and ends with the suffix, and remember the index of the last one that passes. If none passes, the answer is `-1`.

This is correct. The check on one word is cheap, but every call repeats the scan of all of the words. With 10,000 words and 10,000 calls that is about 10⁸ checks: O(W) time per call and O(W) space for the list.

## Record every prefix and suffix pair up front

Each word is at most seven letters, so a word has at most 7 prefixes and 7 suffixes. That makes at most 49 pairs of a non-empty prefix and a non-empty suffix. When the filter is built, take each word in index order and store, for each of its pairs, the word's index in a map. A later word overwrites an earlier one, so each pair ends up holding the largest index that fits it.

A call builds the same key from its prefix and suffix and looks it up. If the key is not there, no word fits, and the answer is `-1`. The work for the words is O(W · 49) to build, and each call is O(1) with a short key.

Take the second example, `words = ["ab", "aab", "b"]`. Building the map, `"ab"` stores the pairs `a`/`b`, `a`/`ab`, `ab`/`b` and `ab`/`ab` at index 0. Then `"aab"` stores its pairs at index 1, overwriting `a`/`b` and `a`/`ab`. A call with prefix `a` and suffix `b` looks up `a`/`b` and gets 1, the largest index.

Because the pairs are keyed by the prefix and suffix separately, a separator is needed between them, so that different splits never share a key.
