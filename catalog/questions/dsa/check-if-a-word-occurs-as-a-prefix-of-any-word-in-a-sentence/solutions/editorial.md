## Compare letter by letter

Walk the sentence one word at a time. Find where each word ends by looking for the next space. A word can hold the search word only if it is at least as long, so skip the short ones. For the rest, compare the search word with the word's first letters, one by one. The first word where every letter matches is the answer. If the walk ends, the answer is -1.

This is correct. Each word takes at most as many letter checks as the search word is long, which is at most 10. With a sentence of at most 100 letters, the cost is small, so this is a fine approach. It is O(n × m) time for a sentence of n letters and a search word of m letters, and O(1) extra space.

## Split into words and check the start

Split the sentence at its spaces, which gives the words in order. Check each word with a single "starts with" test. The first word that passes gives its position, counted from 1. If none passes, return -1.

On `bake the cake` with `ca`, the words are `bake`, `the` and `cake`. `bake` does not start with `ca`. `the` does not either. `cake` does, so the answer is 3.

The split takes O(n) time and space, and the scan of the words is O(n) more. Because the first match is returned, the scan stops early when it can.
