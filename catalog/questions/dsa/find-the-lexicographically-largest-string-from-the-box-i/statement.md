You have a word and a number of friends, `num_friends`. Cut the word into exactly `num_friends` non-empty pieces. Cuts go between letters only, so joining the pieces in order gives back the word.

Make every possible way to cut the word, and put every piece from every way into one box. Return the largest string in the box. Compare strings the way a dictionary orders words: letter by letter, and a string that is the start of a longer string is smaller.

## Constraints

- `1 <= word.length <= 5 * 10^3`
- `word` consists only of lowercase English letters.
- `1 <= num_friends <= word.length`
