You are given a list of lowercase words, indexed from 0.

Say a word a is a prefix and suffix of a word b when b begins with a and also ends with a. A word is its own prefix and suffix, but a pair always uses two different positions.

Count the pairs of positions i and j with i less than j, where words[i] is a prefix and suffix of words[j]. Return that count.

## Constraints

- 1 <= words.length <= 50
- 1 <= words[i].length <= 10
- words[i] contains only lowercase English letters.
