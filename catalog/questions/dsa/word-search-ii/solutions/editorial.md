## Search the board once for each word

Finding one word is a walk: start at its first letter and step to a neighbour that holds the next one. The hard part is the list, which can hold 30,000 words.

The simplest way is to search for each word on its own. Try every cell as its first letter. Mark each cell while it is on the walk, so no word uses it twice. Unmark it when the walk leaves, so other walks can use it.

The picture below runs this on a small board with three words: `pi`, `pit` and `pip`. Watch the first two columns of the word grid fill again and again.

<figure data-figure="each-word"></figure>

The answer is right, but `pi` was walked three times. Each word also tries every cell as a start. On a 12 by 12 board, 30,000 words make over 4 million starts.

For W words of up to L letters, the time is O(W · m·n · 4·3^(L-1)). The first step has four directions, and each later one has at most three. Space is O(L + m·n), for the calls and the marks.

## One walk, following a trie of the words

Words that start alike can share one walk, if we can always see which letters may come next.

So put the words into a tree of letters first. A word follows the letters that are there and adds only the missing ones. The picture below does this for the same three words. Grey letters cost nothing: they were in the tree already.

<figure data-figure="build"></figure>

Eight letters became four places in the tree. This tree is called a trie, or prefix tree.

Now walk the board and the trie together. Step onto a cell only if the trie has its letter next. If it doesn't, no word starts that way, so turn back at once. Exploring like this, and undoing each step on the way back, is depth-first search with backtracking.

In the picture below, watch the blue path grow in both places. Then watch what each crossed-out cell rules out.

<figure data-figure="walk"></figure>

One walk over `p` and `i` served all three words. The other three starts ended after one look each.

### Why it's correct

Take any word the board can spell. Its path starts at some cell, and we try every cell. Each letter of the path is in the trie, so the walk never turns back before the end. And the code marks used cells, with a `#`, so it never spells a word the board can't.

Two slips break this:

- **Stopping at a found word.** `pit` starts with `pi`, so the walk must go on. The test `prefix-words` catches this.
- **Leaving a found word in the trie.** Another path may spell it again, and it would be reported twice. The test `repeated-paths` catches this.

The Python code also drops a letter from the trie once no word is left on it or after it. That changes no answer. It saves later walks from following letters that lead nowhere.

### Cost

Building the trie takes O(S) time, where S is the total length of the words. The search is O(m·n·4·3^(L-1)) at worst, and the trie usually stops walks much sooner. The number of words no longer multiplies the walks.

Space is O(S) for the trie, plus O(L) for the calls.
