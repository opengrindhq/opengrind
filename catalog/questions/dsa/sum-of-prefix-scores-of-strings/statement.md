You are given an array `words` of `n` non-empty strings, made of lowercase English letters.

For a string `term`, its score is the number of entries `words[i]` that start with `term`. A string starts with itself, so a word always counts toward its own prefixes.

For each word, look at the prefix of every length from 1 up to the word's own length, take each prefix's score, and add those scores together. Put that total at the word's position in the answer list, so the answer has one entry per word, in the original order. An entry that repeats in the list counts once for each copy.

## Constraints

- `1 <= n <= 1000`
- `1 <= words[i].length <= 1000`
- `words[i]` consists of lowercase English letters.
