You get one sentence made of lowercase words separated by single spaces. Split it into words.

For each word, count its vowels (a, e, i, o, u) and its consonants (every other letter). The word's score is the absolute difference between those two counts.

Return the words sorted by score, smallest first. Words with the same score are sorted alphabetically. A word that appears more than once is returned once for each time it appears.

## Constraints

- `1 <= sentence.length <= 10^5`
- `sentence` has only lowercase letters and single spaces
- `sentence` has no leading or trailing spaces
