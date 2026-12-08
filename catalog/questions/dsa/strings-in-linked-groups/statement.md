Every word here is made of distinct lowercase letters, and only the set of its letters matters. Two words are linked when one letter set can become the other in a single move. A move adds one letter, removes one letter, or replaces one letter with any letter, the same letter included.

Words belong to the same group when they are linked directly, or through a chain of linked words. A word that is linked to nothing forms a group by itself.

Return a list of two numbers: how many groups there are, and how many words the largest group holds.

## Constraints

- `1 <= words.length <= 2 * 10^4`
- `1 <= words[i].length <= 26`
- `words[i]` has only lowercase English letters, and no letter appears twice in one word.
