You have a word and a number of friends, `num_friends`. Cut the word into exactly `num_friends` pieces, one for each friend. Every piece has at least one letter, and joining the pieces in order gives back the word.

Make every possible way to cut the word, and put every piece from every way into one box. Return the largest string in the box.

The largest string is the one that comes last in dictionary order. Strings are compared letter by letter, and a string that is the start of a longer string is smaller.

The picture shows one of the ways to cut a word.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 5000`
- `word` consists only of lowercase English letters.
- `1 <= num_friends <= word.length`
