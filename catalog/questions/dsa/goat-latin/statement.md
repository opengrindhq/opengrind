Turn a sentence into Goat Latin, a made-up language. A sentence is words separated by single spaces, and the words are numbered from 1, starting at the left. Change every word like this:

- If the first letter is a vowel (`a`, `e`, `i`, `o` or `u`, in lower or upper case), leave the letters as they are. Otherwise, move the first letter to the end and keep its case.
- Then add `ma` to the end.
- Then add one `a` for each place up to the word's own: one for the first word, two for the second, and so on.

Return the changed words in the same order, joined by single spaces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sentence.length <= 150`
- The sentence has only English letters and single spaces between words.
- The sentence has no leading or trailing spaces.
