You are given an array `ideas` of different words, each made of lowercase letters. A company name is built from two of them.

Pick two different words from `ideas`, in order, and swap their first letters. This gives two new words. If neither new word is in `ideas`, they form a company name: the first new word, a space, then the second.

The picture shows one swap: `red` and `blue` give the name `bed rlue`.

<figure data-figure="question"></figure>

Picking the same two words in the other order gives a different name, such as `rlue bed`. Return how many distinct company names can be formed. If there are none, return `0`.

A word can be a single letter. Swapping then replaces the whole word.

## Constraints

- `2 <= ideas.length <= 5 * 10^4`
- `1 <= ideas[i].length <= 10`
- Every `ideas[i]` consists of lowercase English letters.
- All the words in `ideas` are different.
