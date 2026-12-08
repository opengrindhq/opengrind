You get two lists of the same length, `words` and `groups`. Word `words[i]` belongs to group `groups[i]`, and every group value is 0 or 1.

Pick some of the positions. The picked words must keep their original order, and every two words that sit next to each other in your pick must come from different groups.

Return the words of a longest valid pick. If several picks tie for the longest, return any one of them.

## Constraints

- `1 <= words.length == groups.length <= 100`
- `1 <= words[i].length <= 10`
- Every `groups[i]` is 0 or 1.
- All the words are distinct.
- Every word contains only lowercase letters from `a` to `z`.
