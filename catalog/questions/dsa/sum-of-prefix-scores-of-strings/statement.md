You are given an array `words` of `n` non-empty strings, made of lowercase English letters. The same word may appear more than once.

A prefix's score is the number of entries in `words` that start with it. A word starts with itself, and each copy of a repeated word counts.

<figure data-figure="question"></figure>

For each word, take its prefix of every length, from its first letter up to the whole word, and add up their scores. Return a list with one total for each word, in the order of `words`.

## Constraints

- `1 <= n <= 1000`
- `1 <= words[i].length <= 1000`
- `words[i]` consists of lowercase English letters.
