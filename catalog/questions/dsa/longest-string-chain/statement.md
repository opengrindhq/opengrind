Word `A` is a *parent* of word `B` when inserting exactly one letter somewhere in `A`, at the front, at the end or in between, gives `B`. The other letters keep their order.

A *chain* is a list of words in which each word is a parent of the next. A single word is a chain of length 1.

<figure data-figure="question"></figure>

You are given a list `words`. Choose words from it to build a chain, in any order, using each entry at most once. The same word may appear more than once in the list.

Return the length of the longest chain you can build.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 16`
- `words[i]` contains only lowercase English letters.
