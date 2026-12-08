## Scan the range and test each word's ends

A word counts when its first letter is a vowel and its last letter is a vowel. Nothing in the middle of the word matters, so there is no need to read it.

Walk through the positions from `left` to `right`, both included. For each word, look at its first and last letter. If both are vowels, add one to the count. A one-letter word has the same letter at both ends, so the same test covers it.

Each word costs the same small amount of work, because a word is at most 10 letters and we read only two of them. The walk visits each position in the range once: O(n) time, where n is the number of words, and O(1) extra space for the counter.

On the first example, `words = ["sky", "ewe", "ioa", "tree", "owl"]` with `left = 1` and `right = 3`:

| Position | Word | First | Last | Counts? | Count so far |
|---|---|---|---|---|---|
| 1 | ewe | e (vowel) | e (vowel) | yes | 1 |
| 2 | ioa | i (vowel) | a (vowel) | yes | 2 |
| 3 | tree | t (consonant) | e | no | 2 |

The answer is 2. The word `owl` at position 4 is outside the range, so it is never looked at.
