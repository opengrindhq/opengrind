## Compare every pair of positions

Split the sentence into words. If there are not as many words as letters, the answer is no. Otherwise compare every pair of positions `i` and `j`. The two letters at those positions must be equal exactly when the two words are equal. If that fails for any pair, return false. Checking every pair covers both rules, since it catches two letters sharing a word and one letter with two words. That takes O(m^2) comparisons for `m` words.

## Keep two maps, one each way

The two rules are two one-to-one maps. Keep one map from letters to the word each letter stands for, and one map from words to the letter each word stands for. Walk the letters and the words together. For each pair, check that the letter's word matches the current word, and that the word's letter matches the current letter. If either check fails, return false. Each pair is handled once with a constant number of lookups, so this is O(n) time, where `n` is the size of the input, and O(n) space for the two maps.

Take `pattern = "xyyx"` and `s = "red blue blue red"`:

| Position | Letter | Word | Letter's word so far | Word's letter so far | Result |
|---|---|---|---|---|---|
| 0 | x | red | (none) | (none) | set x to red, and red to x |
| 1 | y | blue | (none) | (none) | set y to blue, and blue to y |
| 2 | y | blue | blue | y | matches |
| 3 | x | red | red | x | matches, return true |
