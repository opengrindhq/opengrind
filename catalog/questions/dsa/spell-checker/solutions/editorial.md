## Scan for each shorter prefix

When the query is misspelled, we don't know how much of its front is right. The whole dictionary may match only its first letter, or one word may match nearly all of it.

First check whether the query is a dictionary word. If it is, return an empty list.

Otherwise try the prefixes from longest to shortest. For each one, check every word and keep those that start with it. The first prefix that finds a word gives the answer.

The picture below does this for `internel`. Watch the second row: one letter less, and the whole dictionary is checked again.

<figure data-figure="scan"></figure>

The prefix `inter` would have added `interval` and `internal`, which match less of the query. So stopping at the first prefix found is right.

A query of 20 letters has 20 prefixes. With 100,000 words, that can mean 2 million checks, each reading up to 20 letters. For a query of `q` letters, `N` words and at most `L` letters in a word, that is O(q × N × L) time. Besides the output, it keeps only the current prefix, O(q) space.

## Trie walk with stored words

Each prefix is the one before it with one more letter. So we can follow the query letter by letter, if the words are already grouped by prefix.

Put the dictionary into a tree with one letter on each node. A path from the root spells a prefix, and words that start the same share their first nodes. This tree is called a trie. Every node also stores the words that pass through it.

In the picture below, watch the numbers on `c`, `a` and `t` grow.

<figure data-figure="build"></figure>

Now walk the query down from the root. When a letter has no node, or the query ends, stop. The words stored at that node are the answer.

<figure data-figure="walk"></figure>

### Why it's correct

A word passes through a node exactly when it starts with that node's prefix. So the walk goes on while some word still matches, and it stops at the longest matching prefix. That node stores every word with that prefix and no others. If the first letter has no node, the walk never leaves the root, and the answer is empty.

Two mistakes break this:

- **Suggesting every word with the same first letter.** For `internel`, that adds `interval` and `internal`. The answer is only `internet`.
- **Skipping the check for a correct spelling.** A dictionary word always matches itself, as the picture below shows. The walk would do the same, so the check comes first here too.

<figure data-figure="no-check"></figure>

### Cost

Every letter in the dictionary is one step when the trie is built, and the query adds at most `q` more. With `T` letters in all, that is O(T + q) time. That is at most about 2 million letters, where the scan could read about 21 million.

A word is stored once for each of its letters, so the trie has O(T) entries. In Python, Java and JavaScript an entry points to the word. The C++ code copies the word each time, which can take up to `L` times more time and space.

For one query, the trie is not the only way to get this time. One pass that counts how many front letters each word shares with the query also reads each letter once. The trie pays off when many queries use the same dictionary: build it once, and each query is a short walk.
