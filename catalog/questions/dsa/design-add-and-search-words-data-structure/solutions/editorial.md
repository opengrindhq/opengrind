## Keep a list and scan it on every search

A dot can be any letter, so a query doesn't name one word. `.ad` could be bad, dad, mad or 23 other words. The search has to find out whether any of them was added.

The simplest way keeps every added word in a list. A search compares the query with each stored word in turn. A word of another length is skipped. Otherwise the letters are compared one by one, and a dot agrees with any letter.

The picture below walks the fourth example: four words are added, then `.ad` is searched. Each step takes the next stored word. Watch the list: every word before the match is read and crossed out.

<figure data-figure="scan"></figure>

It is always right, because every stored word gets a fair comparison. But one search may read every letter stored. With 5,000 stored words of 25 letters, one search makes about 125,000 letter checks, and there can be 5,000 searches. That is O(W × L) per search, for W stored words of length L, and too slow.

## Store the words in a prefix tree

Words that start the same repeat the same comparisons. In the list, mud and mad are both read from the m. So store each start once: put one letter on each node, linked from the node of the letter before it. Each word is then a path down from the root, and words that start the same share the first part of it. This is a trie, or prefix tree.

A path says some word starts that way. It doesn't say a word ends there: dad is a path inside dads. So the node where a word ends gets a mark, drawn as a double outline.

Adding a word follows its letters from the root. It adds a node for each letter that has none, and marks the last node. The picture below builds the tree for the fourth example. Watch dads: only its s is marked. Then watch mad reuse the m that mud made.

<figure data-figure="build"></figure>

A search walks the same way, one query letter per step.

- A letter follows the one branch with that letter. If there is none, this way is a dead end.
- A dot tries every branch in turn. If one leads to a dead end, back up and try the next.
- When the query is used up, the answer is whether the node is marked.

Trying a branch and backing up when it fails is called backtracking, a kind of depth-first search. The picture below runs it on `.ad`. Watch three things. The dot takes b, and the walk dies at once, because nothing after b is an a. It takes d, and the walk reaches the end of the query at a node with no mark. It takes m, and the a under it leads to the marked d of mad. The u under m is never touched.

<figure data-figure="walk"></figure>

### Why it is correct

A node at depth i is reached only by a path whose letters agree with the first i letters of the query. A letter allows one branch, and a dot allows all of them, so no agreeing path is skipped. The walk answers true only at depth L, the query's length, on a marked node. That is a stored word of the same length that agrees at every position.

The mark is the trap. Without it, `.ad` would stop at dad and answer true: right by luck, since mad is there too. The `prefix-only` test isn't so lucky: add zebra, and zeb would be found. The other slip is treating the dot as a plain letter, which `dot-query-trap` catches.

### Cost

Adding a word takes one step per letter, O(L). A search with no dot visits at most L + 1 nodes, one per letter, however many words are stored. Each dot can multiply the branches by 26 at most. With d dots, that is at most 26^d paths of L letters, O(26^d × L). The walk also never visits a node twice, so it is never more than the size of the tree. Space is one node for each letter not shared with an earlier word: at most the total letters added.
