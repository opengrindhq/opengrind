You get a string `sentence` made of words. The words are joined by one space each, and the string has no spaces at either end. Letters can be lowercase or uppercase, and the two cases are treated as different letters.

Walk around the words in a loop. Each word has a first letter and a last letter. The sentence passes the loop test when every word's final letter is the same as the next word's first letter, and the final word's last letter is the same as the very first word's first letter. A one-word sentence passes when its first and last letters are the same.

Return `true` if the sentence passes the loop test, and `false` otherwise.

## Constraints

- `1 <= sentence.length <= 500`
- `sentence` contains only letters and spaces.
- Each pair of neighbouring words is separated by exactly one space.
- The first and last characters of `sentence` are not spaces.
