You get a list of words. Every word has the same length. Positions are counted from zero, so the first letter sits at an even position.

In one move, you may swap two letters at even positions of a word, or swap two letters at odd positions of the same word. Two words are alike when a series of such moves can turn one of them into the other.

Every word belongs to exactly one group: the group holds all the words that are alike to it. Return the number of groups.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 20`
- `words[i]` contains only lowercase English letters.
- Every word has the same length.
