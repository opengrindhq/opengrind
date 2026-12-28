You are given `words`, a list of `n` lowercase strings. You build one string from them, taking the words in order.

Let `join(x, y)` be `x` followed by `y`, with one change. If the last letter of `x` equals the first letter of `y`, one of those two letters is removed. So `join("cat", "tab")` is `"catab"`, and `join("dog", "rat")` is `"dograt"`. A join never removes more than one letter.

Start with `words[0]`. Then, for each next word, replace your string `s` with one of these:

- `join(s, word)`, which puts the word on the right
- `join(word, s)`, which puts the word on the left

Return the smallest possible length of the final string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `1 <= words[i].length <= 50`
- each `words[i]` consists of lowercase English letters
- words may repeat
