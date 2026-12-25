You get a string `sentence`: one or more words, with exactly one space between neighbouring words. There is no space at the start or the end.

The sentence is **circular** when both of these hold:

- The last letter of every word is the same as the first letter of the next word.
- The last letter of the last word is the same as the first letter of the first word.

<figure data-figure="question"></figure>

A sentence of one word is circular when its first and last letters are the same. Uppercase and lowercase letters are different, so `A` and `a` do not match.

Return `true` if the sentence is circular, and `false` otherwise.

## Constraints

- `1 <= sentence.length <= 500`
- `sentence` contains only uppercase and lowercase English letters and spaces.
- Neighbouring words are separated by exactly one space.
- `sentence` does not start or end with a space.
