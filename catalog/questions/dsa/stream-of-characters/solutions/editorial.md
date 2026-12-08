## Compare every word on every query

Keep the whole stream as a string. On each query, add the letter to it, then test every word to see whether the stream ends with that word. The answer is true when one word matches.

This is correct and easy to explain. But each query tests up to 2,000 words, so the work is about the number of queries times the number of words times their length, and the stream string keeps growing. The limits are small enough that it still finishes, but it does far more work than needed, so it is a starting point rather than the answer.

## Look up every recent suffix in a set

A match is always an ending of the recent letters. No word is longer than 200 letters, so only the last 200 letters ever matter. Keep those in a string, and keep the words in a set.

On each query, try each ending of the recent letters, from one letter up to the whole recent string, and check each ending against the set. This costs about 200 lookups, each comparing up to 200 letters, so it is O(L²) work per query. It is better than the first approach, but it still builds many substrings on every query.

## Walk a reversed trie from the newest letter

Store each word reversed in a prefix tree. A word that ends in `abc` becomes a path that starts with `c`, then `b`, then `a`, and the last node is marked as a word end. Now a match is a walk that starts at the newest letter and goes back through the stream.

On each query, start at the root and read the stream backwards, one letter at a time, following the tree. Return true at the first marked node. Stop with false as soon as there is no child for the next letter. A walk never goes deeper than the longest word, so each query costs O(L) time, and the whole run is O(total word length + q · L).

Walk through words `ab`, `bc` and `b`, stored reversed as `ba`, `cb` and `b`. The stream `a`, `b`, `c`, `a` gives these answers. After `a`, the root has no child for `a`, so the answer is false. After `b`, the root's child for `b` is a word end, so it is true. After `c`, the root's child `c` leads to `b`, which is the end of `bc`, so it is true. After the last `a`, the root has no child for `a`, so it is false.
