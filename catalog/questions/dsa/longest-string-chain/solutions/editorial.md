## Test every pair of words

Sort the words by length and keep the best chain for each one, filled in from shortest to longest. For a word, look at every shorter word and ask whether it is a parent: is the word exactly that word with one letter added? Take the best chain among the parents and add one.

The parent test is correct, and at these limits the method works. But it checks every pair of words, up to a million pairs, and each check tries every letter position. Time is O(n² · L²) for L letters per word, and the extra space is O(n).

## Delete one letter and look up the shorter word

A chain ends at some word, and the word just before that end is the same word with one letter removed. So the best chain ending at a word is one more than the best chain ending at one of its letter-removed versions.

Sort the words by length, so every shorter word is settled first. For each word, delete each letter in turn, look the result up in a table of best chains, and keep the largest value seen, plus one. Store the result for the word in the table.

Walk through `["x", "yx", "xy", "xyz", "zxy"]`:

| Word | Letter-removed versions found in the table | Best chain ending here |
|---|---|---|
| x | none | 1 |
| yx | x (delete the y) | 2 |
| xy | x (delete the y) | 2 |
| xyz | xy (delete the z) | 3 |
| zxy | xy (delete the z) | 3 |

The largest value is 3. There are n words, and each one makes at most L deletions, each a string operation of length L. Time is O(n · L²), and the table takes O(n · L) space.
