Each sentence is a list of words separated by single spaces, with no leading or trailing space. A word uses only uppercase and lowercase English letters.

A sentence can be turned into another by inserting a run of words, possibly none, at one place: before the first word, after the last word, or between two words. The inserted words must be separated from the words around them by spaces, so a word cannot be glued onto a neighbour. Two sentences are similar when one of them can be turned into the other this way.

Given two sentences, return `true` if they are similar, and `false` otherwise.

## Constraints

- `1 <= sentence1.length, sentence2.length <= 100`
- `sentence1` and `sentence2` use only uppercase and lowercase English letters and spaces.
- The words in each sentence are separated by a single space.
