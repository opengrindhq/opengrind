## Count the words for every prefix

One word can have a thousand prefixes, and each prefix's score depends on the whole list.

The simplest way takes each prefix of each word and checks every word in the list against it. The number that start with it is the prefix's score. Add the scores up for each word.

The picture below does this for `to`, `tea`, `ten` and `to`. The second tint in the grid marks a prefix that was scored before.

<figure data-figure="scan"></figure>

Five of the ten scans gave a score we already had. Even without repeats, each prefix costs a pass over the list.

With 1,000 words of 1,000 letters there are a million prefixes. Each is checked against 1,000 words, which makes a billion checks, and one check may read up to 1,000 letters. For `n` words of at most `L` letters, that is O(n² × L²) time. The space is O(n + L), for the matching positions and the current prefix.

## Tally every prefix in a map

A word adds one to the score of each of its own prefixes, and to nothing else. So one pass over the words can work out every score.

Keep a map from each prefix to its tally. For every word, add one to the tally of each of its prefixes. In the picture below, watch the entry for `t`: every word raises it.

<figure data-figure="tally"></figure>

Then go through the words again and add up the tallies of each word's prefixes. This must wait until every word is in, or the tallies are too low.

The scans are gone, but each prefix is still built as a string of its own. A word of 1,000 letters makes prefixes of 1, 2, 3 letters and so on, about 500,000 letters in all. So this takes O(n × L²) time, and up to as much space for the map's keys.

## Build a trie that counts the words through each node

Each prefix is the one before it with one more letter. So a prefix doesn't need a string of its own. It can be one step on from the last.

Put the words into a tree with one letter on each node. A word starts at the root and moves down a letter at a time, adding a node where one is missing. A path from the root spells a prefix, so words that start the same share their first nodes. This tree is called a trie.

Keep a count on each node, and add one each time a word passes through. In the picture below, watch which letters need a new node.

<figure data-figure="build"></figure>

Ten letters went in, and only five nodes were needed. Now walk each word again from the root and add up the counts it passes.

<figure data-figure="read"></figure>

### Why it's correct

Each node stands for one prefix. A word passes through a node exactly when it starts with that prefix, so the final count is that prefix's score. A word's walk passes each of its prefixes once, so the sum is its answer.

Two mistakes break this:

- **Counting a repeated word once.** Each copy is an entry of its own. On `["ab", "ab"]` this returns 2 for each word, and the answer is 4.
- **Scoring a word against only part of the list.** On `["xyz", "xy", "q"]`, scoring each word against itself and later words gives 2 for `xy`. The answer is 4, because the earlier `xyz` counts too. Adding up while still inserting fails in the same way: it misses the words still to come.

### Cost

Each letter is one step when its word goes in and one step when it is read back. With `S` letters in the whole list, that is O(S) time. A letter adds at most one node, so the space is O(S). In C++ and Java each node holds 26 child slots, one for each letter of the alphabet, which is a fixed amount.
