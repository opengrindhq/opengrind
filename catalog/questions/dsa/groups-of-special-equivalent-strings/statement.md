You get a list of words, all of the same length. Positions in a word are counted from zero, so the first letter sits at an even position.

In one move, you may swap two letters at even positions of a word, or two letters at odd positions of it. Two words are alike when some number of moves, possibly none, turns one into the other.

<figure data-figure="question"></figure>

A group holds all the words that are alike to each other, and every word belongs to exactly one group. A word alike to no other is a group of its own. The same word may appear more than once, and its copies share a group.

Return the number of groups.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 20`
- `words[i]` contains only lowercase English letters.
- Every word has the same length.
