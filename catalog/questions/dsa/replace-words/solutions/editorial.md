## Check every root for every word

Split the sentence into words. For each word, go through every root and compare the two letter by letter. Keep the shortest root that the word starts with. If none matches, keep the word. With W words, D roots and L as the longest root, the time is O(W D L). At the largest sizes that is up to 10^8 letter comparisons. That is a lot of work, but it stays bounded, and the check is a correct answer. The work grows with every extra root.

## Walk each word down a trie

Put the roots into a trie, a tree with one level per letter. Mark the node where each root ends. Then take each word and walk down the trie one letter at a time.

The first marked node you reach is the shortest root that the word starts with, so the walk stops there. If the walk runs out of trie nodes first, no root matches and the word stays the same. Building the trie costs the total length of the roots. Each word costs at most its own length. The time is O(total root length + total sentence length), and the space is O(total root length).

Walk through example 1, dictionary `["tar","fly"]` with sentence `tarantula flying tar`. The trie holds the path t, a, r with a mark at r, and the path f, l, y with a mark at y. For `tarantula`, the walk reaches the mark after `tar`, so the word becomes `tar`. For `flying`, the walk reaches the mark after `fly`. For `tar`, the walk reaches the mark on its last letter, so it stays `tar`. The sentence is `tar fly tar`.
