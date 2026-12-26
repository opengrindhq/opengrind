You are given a title made of one or more words. Each word uses only English letters, in any mix of upper and lower case. A single space separates neighbouring words.

Rewrite every word by its length:

- A word of one or two letters is all lower case.
- A longer word starts with an upper-case letter, and its other letters are lower case.

Return the rewritten title, with the words in the same order and single spaces between them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= title.length <= 100`
- `title` has only upper-case and lower-case English letters and spaces.
- `title` has no space at either end, and exactly one space between words.
