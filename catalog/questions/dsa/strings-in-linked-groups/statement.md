You are given a list `words`. Every word is made of different lowercase letters. The order of the letters in a word doesn't matter, only which letters it has.

Two words are **linked** if one move turns the letters of one into the letters of the other. A move is one of these:

- add one letter,
- remove one letter,
- replace one letter with another, or with itself. So two words with the same letters are linked.

Linked words are in the same **group**. So are words joined by a chain of links. A word with no links is a group of its own.

Return a list of two numbers: how many groups there are, then how many words the largest group holds. If a word appears more than once in `words`, every copy counts.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 2 * 10^4`
- `1 <= words[i].length <= 26`
- `words[i]` has only lowercase English letters, and no letter appears twice in one word.
