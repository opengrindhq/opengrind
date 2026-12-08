For each word, count how many of its letters appear in `chars`. Each position of the word counts once, so a letter that appears three times in the word and is listed in `chars` adds three. Listing the same character twice in `chars` does not change the count.

If the count is even, keep the word as it is. If the count is odd, reverse the word.

Return a new list of the results, in the same order as `words`.

## Constraints

- `1 <= words.length <= 100000`
- `1 <= words[i].length <= 100`
- `1 <= chars.length <= 26`
- Every word and every character is made of lowercase English letters, and each entry of `chars` is a single letter.
