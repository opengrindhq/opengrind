## Compare each word with every other word

A prefix has to be long enough to leave every other word behind, and no longer. The hard part is knowing which other word it has to beat.

Take one word and compare it with all the others. Count how many first letters each pair shares. If the largest count is 2, some other word has the same first two letters, so two letters are not enough. Three are, because no word shares three.

So the answer is always one letter past the largest count. There is always such a letter, because no word is a prefix of another.

The picture below does this for `["plum", "kiwi", "pear", "plot", "peak"]`. Each step fills one row of the grid of pairs.

<figure data-figure="every-pair"></figure>

This is correct, but it compares all the pairs. With 3,000 words that is about 9 million comparisons. For `n` words with `S` letters in total, the time is O(n × S). The counts and the answers take O(n + S) space.

In the grid, only the largest number in a row matters. Can we find it without filling the row?

## Compare neighbours in sorted order

Put the words in alphabetical order. Words that start alike now stand together, so a word's closest match is right beside it.

The picture below shows why, on the same five words.

<figure data-figure="between-words"></figure>

So each word needs two comparisons: the word above and the word below. Take the larger count and add one letter.

The picture below runs this. Watch the grid: only the cells beside the diagonal are filled, and the crossed ones are never compared. Each answer goes back to the place its word had in the input.

<figure data-figure="neighbours"></figure>

### Why no closer match is missed

Suppose a word further down shares `k` first letters with ours. Every word between the two must start with those same `k` letters, or it would sort outside them. The word just below ours is one of these, so it shares at least `k` letters too. The same holds going up.

### The trap: looking one way only

The closest match can be on either side. The picture below runs a version that only looks at the word above, on `["ax", "bb", "bc"]`.

<figure data-figure="above-only"></figure>

It returns `b` for `bb`, but `bc` starts with `b` as well.

### Cost

Sorting takes about `log n` rounds, and each round reads at most all `S` letters. That is O(S log n) time. The comparisons after it read each word at most four times, so they add only O(S). The sorted copy and the answers take O(S) space.

A trie also works: a tree with one letter on each node, where words that start alike share a path. Keep on each node a count of the words that pass through it. A word's answer ends at the first node with a count of 1. That takes O(S) time, but builds up to one node for every letter.
