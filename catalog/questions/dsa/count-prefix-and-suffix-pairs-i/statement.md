You are given a list of lowercase words, `words`, with positions counted from 0.

Two positions `i` and `j` make a pair when `i` is less than `j` and `words[j]` both starts with `words[i]` and ends with `words[i]`. So the earlier word is a prefix and a suffix of the later one.

Return how many pairs there are.

<figure data-figure="question"></figure>

The two places where the earlier word appears may overlap: `aba` starts with `aba` and ends with `aba`, so two equal words make a pair. The two positions don't have to be next to each other, and one word can be in several pairs. If no two positions make a pair, the answer is 0.

## Constraints

- `1 <= words.length <= 50`
- `1 <= words[i].length <= 10`
- `words[i]` contains only lowercase English letters.
