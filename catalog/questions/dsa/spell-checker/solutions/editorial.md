## Scan for each shorter prefix

Check the query against the dictionary first. If it is there, nothing needs fixing and the answer is empty. Otherwise try the query's prefixes from longest to shortest. For each one, look at every word and keep those that start with it. The first prefix that any word matches gives the suggestions.

This is simple and correct. With up to 100,000 words and up to 20 prefix lengths, it checks every word many times. Time is O(q × N × L) for a query of length q, N words and words of length at most L. Extra space is O(1), besides the output.

## Trie walk

Build a prefix tree over the dictionary. Each node stores the words that pass through it. Then walk the query down the tree, one letter at a time. The walk stops at the last letter that has a matching child. That node is the longest shared prefix, and its stored words are the answer.

Building the tree touches each letter of each word once, so the time is O(T), where T is the total number of letters in the dictionary, plus O(q) for the walk. Space is O(T), since each word is stored once at each of its nodes.

## Walkthrough

Take the dictionary `cat`, `cats`, `cattle` and `dog`, with the query `catx`. `catx` is not in the dictionary, so keep going. The walk follows c, then a, then t, and all three exist. The next letter, x, has no child under t, so the walk stops at the node for t. That node stores cat, cats and cattle. Those three words are the answer.
