You are given a list of `words`. Can all of them stand in one circle?

In the circle, each word's last letter must be the first letter of the next word. The last word leads back to the first in the same way. You may put the words in any order, but every word must be used exactly once. A word that is in the list twice must be used twice.

Return `true` if such a circle exists, and `false` otherwise. A single word makes a circle when its first and last letters are the same.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 10^5`
- Each word has 1 to 20 lowercase English letters.
