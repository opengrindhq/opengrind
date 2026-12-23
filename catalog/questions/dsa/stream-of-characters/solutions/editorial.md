## Compare every word on every query

A match must end at the newest letter. But we don't know which word it is, or how long, so we don't know where it starts.

The simplest way is to try them all. Keep the stream as a string. After each letter, check every word against the end of it, and stop at the first word that fits.

The picture below runs the fourth example. Watch the grid: each letter fills one column, and a `false` needs the whole column.

<figure data-figure="every-word"></figure>

It is always right, because every word gets a fair check. But most letters end no word, and each of those costs one check per word. With 2,000 words and 40,000 letters, that is 80 million checks. The time is O(q × w × L) at worst, for q queries and w words of at most L letters. The stream and the words are stored, so the space is O(w × L + q).

## Look up every recent suffix in a set

Turn it round. Instead of asking about each word, ask about each ending, or suffix, of the stream. A match is never longer than the longest word, so only the last L letters matter.

Put the words in a hash set, which finds a word without scanning the others. After each letter, look up the last letter, then the last two, and so on, up to L.

<figure data-figure="endings"></figure>

The number of words no longer matters. But look at the second letter, `e`. No word ends in `e`, so looking up `te` was wasted. The set couldn't tell us, because it only knows whole words.

One query makes up to L lookups, and each builds and hashes up to L letters. That is O(L²) per query: about 20,000 letters read when L is 200. The space is O(w × L) for the set, plus L letters of the stream.

## Walk a reversed trie from the newest letter

We want to stop as soon as no word ends with the letters read. So store the words in a way that answers "does any word end like this?" after each letter.

A trie, or prefix tree, does this for the starts of words. It keeps one letter on each node, and words that start the same share a path. We need the ends of words, so we put each word in backwards. Then words that end the same share a path from the root.

<figure data-figure="build"></figure>

The double outline marks a node where a word is complete. `at` is complete in the middle of the path to `eat`, so a mark can sit on a node with more nodes below it.

Each query starts at the root and reads the stream from the newest letter back, moving one node down for each letter. It stops in one of three ways:

- It reaches a marked node. A word ends at the newest letter, so the answer is `true`.
- There is no node for the next letter. The answer is `false`.
- The stream has no more letters. The answer is `false`.

<figure data-figure="walk"></figure>

Compare the two grids. At the second letter, the root has no branch `e`, so the walk stops after one letter. In the last column it stops after two. With words of 200 letters, stopping early saves far more.

### Why it is correct

After k steps, the walk stands on the node for the last k letters. That node exists only if some word ends with those letters. So if it is missing, no ending of k letters or more can be a word, and stopping is safe. If the node is marked, those k letters are a whole word.

The trap is to accept only a node with nothing below it. With the words `ab` and `b`, the letter `b` must return `true`, but the node for `b` leads on to `ab`. The test `word-before-longer` catches this.

### Cost

A walk goes at most L nodes down, so a query is O(L), however many words there are. Building the tree takes one step per letter of the words, O(w × L). The tree has at most one node for each of those letters. The code also keeps all q letters of the stream, so the space is O(w × L + q). Only the last L letters are ever read, so older ones could be dropped.
