## Keep a list and scan it

A word can be asked about whole, or by how it starts. Both questions must stay quick as the collection grows.

The simplest way keeps every word in a list. `search` reads the list for the exact word. `starts_with` reads every word and checks how it starts.

The picture below steps through the first example, one call at a time. Each insert adds a word to the end of the list. Each question reads the list from the front, and the words it reads are tinted.

<figure data-figure="scan"></figure>

It is always right, because every answer comes from the words themselves. But one question may read every stored letter. After thousands of inserts, each question reads thousands of words. That is O(total letters) per question.

## Keep every word and every prefix in sets

A set answers "is this exact text stored?" in one lookup. So keep each word in one set, and every start of it, its prefixes, in a second set. Then `search` is one lookup in the words, and `starts_with` is one lookup in the prefixes.

<figure data-figure="sets"></figure>

Watch `search("ca")`. "ca" is among the prefixes but not among the words, so the answer is false. After `insert("ca")` it is in both.

The questions are now quick, but inserts are not. A word of L letters has L prefixes, each up to L letters long. So one insert costs O(L²) time and space. A word of 2,000 letters stores about 2 million letters of prefixes.

## Walk one letter per step

The prefixes of "cat" are "c", "ca" and "cat". Each one is the one before it plus a letter. So store each letter once, as a node, linked from the node of the letter before it. All the prefixes of a word are then one path from the root. This tree is called a trie, or prefix tree.

A path says that some word starts that way. It doesn't say that a word ends there: "ca" is a path inside "cat". So the node where a word ends gets a mark, drawn as a double outline.

- `insert` follows the word's letters from the root, adds a node for each missing letter, and marks the last node.
- `search` follows the letters, then checks for the mark.
- `starts_with` only follows the letters.

If a letter has no node, the walk stops there, and both questions answer false.

The picture below runs this on the first example. Watch the node for "a", tinted when a question's walk ends on it. `search("ca")` reaches it, finds no mark, and answers false. `starts_with("ca")` reaches it too, and needs nothing more. Then `insert("ca")` adds no node at all: it only marks the "a" node, and `search("ca")` turns true.

<figure data-figure="letters"></figure>

### Why it is correct

Two words share a path exactly as far as they start the same. So a path from the root spells the start of some stored word, and a marked node ends a stored word. Nothing else makes a path or a mark.

The mark is the trap. Without it, `search` is true for any start of a stored word: add "apple", and "app" is found. The `prefix-not-word` test catches that. The opposite slip asks `starts_with` for a whole word. Then, after only "bake" is added, nothing seems to start with "ba". The `starts-with-trap` test catches that.

### Cost

Each call takes one step per letter of the text it is given. That is O(L) time, however many words are stored. Space is one node for each letter not shared with an earlier word, so at most the total letters inserted.
