A list of words is sorted in an alphabet nobody has told you. The alphabet is the first `k` lowercase letters, in some unknown order. Every word uses only these letters.

The words are sorted the way a dictionary sorts them. To compare two words, read them from the left: the first letter where they differ decides, by which of the two comes first in the alphabet. If one word is the start of the other, the shorter one comes first.

<figure data-figure="question"></figure>

Return one order of the `k` letters that makes the list sorted, as a string with each letter exactly once. A letter that appears in no word must be in it too. Any order that works is accepted.

If no order makes the list sorted, return an empty string.

## Constraints

- `1 <= words.length <= 300`
- `1 <= k <= 26`
- `1 <= words[i].length <= 50`
- Every letter of every word is one of the first `k` lowercase letters.
- Words can repeat.
