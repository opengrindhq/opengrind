## Look up each pair in both directions

Lining up two sentences is easy. The hard part is deciding what a listed pair allows, and what it doesn't.

Take one position at a time. If the two words are identical, the position matches. If they differ, only a listed pair can save it. One position that fails makes the whole answer `false`.

### Searching the list is slow

We could read the whole list of pairs for every position. With `n` words and `p` pairs, that is up to `n × p` comparisons, or a million at the largest sizes. Most of them repeat the same reading of the same list.

So read the list once and put the pairs in a hash set, a collection that answers "is this in it?" in constant time on average. Each position then needs at most one lookup.

### Which order does the set hold?

A lookup asks for two words in one order: the word from `sentence1`, then the word from `sentence2`. The list may have them the other way round.

The picture below keeps each pair only as listed. Watch the last position: the set holds the right two words, but the lookup misses them.

<figure data-figure="one-way"></figure>

A pair counts in either order, so store it in both. For the pair `[x, y]`, add `x` then `y`, and also `y` then `x`. Now it doesn't matter which sentence holds which word.

The picture below runs this on the same example. The first two steps fill the set, and the rest check one position each.

<figure data-figure="walk"></figure>

### Two pairs don't make a third

Suppose fast is paired with rapid, and rapid with quick. It is tempting to call fast and quick similar too. The rules say no, because similarity does not chain.

The next picture draws the set as a grid of every ordered pair of words. Each listed pair fills two cells that mirror each other. Watch the corner cell in row fast, column quick.

<figure data-figure="no-chain"></figure>

The code needs no special case for this. A lookup asks about two words only, and never follows a link through a third. Grouping connected words would answer `true` here, which is wrong. The test `chain-after-match`, the one in the picture, catches that mistake.

### Why it's correct

The set holds exactly the listed pairs, each in both orders. So a lookup succeeds exactly when the two words are listed together. Identical words are accepted before the set matters. That is the rule for one position, and we apply it to all of them.

Check the lengths first. Otherwise a loop that stops at the shorter sentence ignores the extra words. In the third example, `["one"]` against `["one", "two"]` would wrongly return `true`.

### Cost

Filling the set takes two insertions for each pair. Checking takes at most one lookup for each position. A word has at most 20 letters, so each of these is constant work on average. The total time is O(n + p). The set holds up to `2p` entries, so the space is O(p).
