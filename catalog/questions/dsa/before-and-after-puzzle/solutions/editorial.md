## Check every pair

A phrase can merge with any other phrase in the list, before it or after it. We don't know which ones until we look at the words where they would meet.

Only two words matter: the last word of the first half and the first word of the second half. If they are equal, the phrases join. So take each phrase as the first half, and compare its last word with the first word of every other phrase.

When they match, write the first half, then the second half without its first word. Put each merge in a set, which keeps one copy of equal texts. At the end, sort the set.

The picture below runs this on the fourth example. In the grid, the row is the first half and the column is the second half. Each step compares one whole row. A green cell joins and a grey one doesn't.

<figure data-figure="every-pair"></figure>

Nothing is skipped, so it is correct. But most of the cells are grey. The row of `door bell` is all grey: three comparisons, and no merge.

With `n` phrases there are about `n²` comparisons. That is 4 million for 2,000 phrases, even if only a few pairs join.

If `p` pairs join, the time is O(n² + p log n), where the log comes from sorting the merges. The space is O(n + k) for the words and the `k` different merges.

## Index by first word

Take `far side` as the first half. Every phrase that can follow it starts with the same word, `side`. If those phrases were already listed together under `side`, one lookup would find them all.

So build that list first. Go through the phrases once and file each position under the phrase's first word. A table like this, which finds a value by its key, is called a hash map.

The picture below fills the table on the same example. Watch `side`: two phrases start with it, so they share one entry.

<figure data-figure="grouping"></figure>

Now go through the phrases again. For each one, look up its last word and join it with every phrase in that entry, except itself. The merges go into a set, as before.

The next picture shows the same grid. This time a cell is filled only when the table points to it.

<figure data-figure="lookup"></figure>

No cell is grey now. The row of `door bell` took one lookup, not three comparisons.

### Why nothing is missed

Two phrases join only when the second one starts with the first one's last word. That word's entry holds every phrase that starts with it. So the lookup returns all the partners and nothing else.

The table holds every phrase before the first lookup, so the order of the list doesn't matter.

One trap is left. `side by side` starts and ends with the same word, so its lookup finds itself. Compare positions to skip it, not texts. In `["go", "go"]` the two texts are equal but sit at different positions, so they do merge, and the answer is `["go"]`.

The set matters too. Different pairs can give the same merge, as in `["ab c", "c d", "ab c", "c d"]`. Four pairs join there, and all of them give `ab c d`.

### Cost

A phrase has at most 5 short words, so reading, joining or comparing phrases takes constant time. Filling the table takes one step per phrase. The lookups take one step per phrase, plus one for each of the `p` pairs that join.

Keeping the merges in order adds a log factor, so the time is O((n + p) log n). If nearly every pair joins, `p` is close to `n²` and this is no faster than checking them all. The gain comes when few pairs join.

The space is O(n + k): the words and the table hold `n` phrases, and the set holds the `k` different merges.
