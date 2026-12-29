You are given a list of words. You may put the letters of each word in any order, and each word can get its own order. The same word may appear more than once.

Insert the arranged words into a trie. A trie is a tree that stores words letter by letter, so words that begin the same way share nodes. It starts with one root node. Each word then adds one node for every prefix of it that is not already in the trie.

Choose the orders so that the trie has as few nodes as possible, and return that number. The root counts.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 5`
- `1 <= words[i].length <= 4`
- Each word uses only the letters `a`, `b` and `c`.
