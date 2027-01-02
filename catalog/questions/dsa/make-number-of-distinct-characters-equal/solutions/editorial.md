## Swap every pair of positions and recount

One swap changes both words at once. A letter can leave its word, join the other word, or do neither, because copies count once. So it is hard to see which swap would make the counts match.

The simplest way is to try them all. Take each position of `word1` with each position of `word2`. Make the swap, count the distinct letters in both new words, and compare.

The picture below runs this on `abb` and `bcdd`. Each cell of the table is one swap. Watch the last column: the second `d` gives the same counts as the first.

<figure data-figure="every-position"></figure>

It is correct, because no swap is skipped. But two words of 100,000 letters have 10 billion swaps, and each one reads both words again. With lengths `n` and `m`, that is O(n × m × (n + m)) time. The swapped words take O(n + m) space.

## Count letters, then try each pair of letters

The repeated column shows the waste. A distinct count doesn't depend on where a letter sits, or on which copy of it we move. So a swap is decided by two letters, not two positions. There are at most 26 letters on each side, so at most 26 × 26 = 676 swaps to try.

We don't need to rebuild the words either. Count how often each letter appears in each word, once. Now swap two different letters, and ask two questions about each word:

- Did it have exactly one copy of the letter that leaves? Then that letter is gone, and the count drops by one.
- Did it have no copy of the letter that joins? Then that letter is new, and the count rises by one.

The picture below runs this on the same two words. In each row of letter counts, an orange 1 means a letter is gone, and a blue 0 means a letter is new. Twelve swaps of positions become six swaps of letters.

<figure data-figure="letter-pairs"></figure>

### Two equal letters

Swapping a `b` for a `b` changes nothing, so both counts stay as they are. The two questions would get this wrong: a word with one `b` would seem to lose it. On `ab` and `bb`, that mistake brings `word1` down to 1 and returns `true`. The answer is `false`.

This swap still counts as a move. If the words already match and share a letter, swapping that letter for itself is enough.

### Why it is correct

Every swap of positions is a swap of two letters, and we try every pair of letters that the words hold. For each pair, only those two letters can change a word's distinct letters. The two questions cover both, so each new count is exact.

The usual slip is to forget the second copy. The picture below takes one away for every letter that leaves, on `a` and `bb`.

<figure data-figure="copy-stays"></figure>

### Cost

Counting reads each word once, which is O(n + m) time. The 676 pairs at most are a fixed amount of work, whatever the length of the words. The two lists of 26 counts are O(1) space.
