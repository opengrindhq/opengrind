You get a list of words. Two words are similar when they use the same letters. How many times a letter appears doesn't matter, and neither does the order. For example, `"loop"` and `"pool"` are similar, but `"loop"` and `"lamp"` are not.

Count the pairs of positions `i < j` where `words[i]` and `words[j]` are similar. Return that count.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 100`
- `words[i]` has only lowercase English letters.
