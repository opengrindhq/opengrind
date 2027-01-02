You get two lists of the same length, `words` and `groups`. Word `words[i]` belongs to group `groups[i]`, and every group is 0 or 1.

Pick some of the words and keep them in their original order. You may skip words anywhere. Any two words that end up next to each other in your pick must come from different groups.

<figure data-figure="question"></figure>

Return the words of a longest valid pick, in order. If several picks tie for the longest, return any one of them.

## Constraints

- `1 <= words.length == groups.length <= 100`
- `1 <= words[i].length <= 10`
- Every `groups[i]` is 0 or 1.
- All the words are distinct.
- Every word contains only lowercase letters from `a` to `z`.
