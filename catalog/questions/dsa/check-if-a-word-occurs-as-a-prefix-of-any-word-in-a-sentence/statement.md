A sentence is a list of words separated by single spaces. It has no spaces at its start or its end.

Given a `sentence` and a `search_word`, find the first word of the sentence that begins with `search_word`. Words are numbered from 1. A word begins with `search_word` when its first letters are exactly `search_word`. A word that equals `search_word` counts too.

Return the number of that first word. If no word begins with `search_word`, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sentence.length <= 100`
- `1 <= search_word.length <= 10`
- `sentence` holds lowercase English letters and single spaces between words.
- `search_word` holds only lowercase English letters.
