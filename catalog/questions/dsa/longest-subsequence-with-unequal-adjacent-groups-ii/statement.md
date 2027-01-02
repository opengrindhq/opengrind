You are given two lists of length `n`: `words` and `groups`. Word `i` belongs to group `groups[i]`.

Pick as many words as you can, keeping them in their original order. You may skip words. Every two neighbouring picks must follow both rules:

- They come from different groups.
- They have the same length and differ in exactly one letter position.

<figure data-figure="question"></figure>

Return the picked words in order. A single word is always a valid pick. If several picks are longest, return any one of them.

## Constraints

- `1 <= n == words.length == groups.length <= 1000`
- `1 <= words[i].length <= 10`
- `1 <= groups[i] <= n`
- All strings in `words` are distinct.
- `words[i]` consists of lowercase English letters.
