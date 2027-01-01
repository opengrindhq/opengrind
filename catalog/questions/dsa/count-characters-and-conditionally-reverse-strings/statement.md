You get a list of words and a list of letters called `chars`.

For each word, count the positions whose letter appears in `chars`. Every position counts, so a letter the word has three times adds three. Listing the same letter twice in `chars` changes nothing.

If the count is even, keep the word as it is. Zero is even. If the count is odd, reverse the whole word.

<figure data-figure="question"></figure>

Return a new list of the results, in the same order as `words`.

## Constraints

- `1 <= words.length <= 100000`
- `1 <= words[i].length <= 100`
- `1 <= chars.length <= 26`
- Every word is made of lowercase English letters, and each entry of `chars` is one lowercase English letter.
