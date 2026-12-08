Turn a sentence into Goat Latin, a made-up language. The sentence is a list of words separated by single spaces, and every word uses only English letters. Number the words from 1, starting at the left. Change each word in turn:

- If the first letter is one of the five vowels, in either lower or upper case, add `ma` to the end of the word.
- Otherwise, move its first letter to the end, keeping that letter's case, and then add `ma`.
- Then add one `a` for each place the word holds in the sentence: the first word gets one, the second gets two, and so on.

Return the changed words joined by single spaces.

## Constraints

- `1 <= sentence.length <= 150`
- The sentence has only English letters and single spaces between words.
- The sentence has no leading or trailing spaces.
