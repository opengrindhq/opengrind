You are given a list `words` and an array `costs` of the same length. You may reverse `words[i]`, so its letters read backwards, for a cost of `costs[i]`. Leaving a word as it is costs nothing. The words can't change places.

Choose which words to reverse so the list ends up in lexicographic order (dictionary order): each word is less than or equal to the word after it. When one word is the start of a longer one, the shorter word comes first.

Return the smallest total cost of the reversals. If no choice puts the words in order, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 10^5`
- `costs.length == words.length`
- `1 <= words[i].length <= 10`
- Each word uses only lowercase English letters.
- `0 <= costs[i] <= 10^4`
