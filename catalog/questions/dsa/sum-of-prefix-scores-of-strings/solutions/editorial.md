## Count the words for every prefix

For each word, take each of its prefixes, and scan the whole list to count the words that start with that prefix. Add those counts up for the word. This is correct, but it does a full scan of the list for every prefix of every word. With 1,000 words of 1,000 letters, that is a million prefixes, each checked against a thousand words: around a billion prefix checks, each costing up to L letters. Roughly O(n² · L²) time, where L is the longest word.

## Tally every prefix in a map

Put every prefix of every word into a map, counting how often each one appears. Then the score of any prefix is one lookup. This avoids the repeated scans, but each prefix is a string of up to 1,000 letters, and building and hashing all of them still costs O(n · L²) time.

## Build a trie that counts the words through each node

A trie stores each word one letter at a time, so words that share a prefix share the same path. Give each node a count of the words that pass through it. A node on the path for a word is exactly one of that word's prefixes, and its count is that prefix's score.

First insert every word, adding one to the count of each node on its path. Then walk each word through the trie again and add up the counts along the way. The total is the word's answer.

On the example `words = ["x", "xx", "xy"]`, the first pass gives the node for `x` a count of 3, the node for `xx` a count of 1, and the node for `xy` a count of 1. Walking `xx` passes `x` (3) and `xx` (1), so its answer is 4. Walking `xy` gives 3 + 1 = 4, and walking `x` gives 3.

Each letter is inserted once and read once, so the time is O(S), where S is the total length of all the words. The trie uses at most one node per letter, so the space is also O(S).
