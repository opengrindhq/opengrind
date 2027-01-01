A text holds lowercase letters and spaces. You get the text and two indices, `start` and `end`. The substring is the part of the text from index `start` up to, but not including, index `end`.

<figure data-figure="question"></figure>

A word is a run of letters in the substring. Words are separated by one or more spaces, and the substring may begin or end with spaces. If the range cuts a word of the text, the letters inside the range still make a word.

Return a list of strings:

- First, the number of words in the substring, written in digits.
- Then each word that appears more than once in the substring, listed once each, in alphabetical order.

If the substring has no words, return `["0"]`. Words match only when they are spelled the same, so `ab` and `abc` are different words.

## Constraints

- `0 <= start <= end <= text.length <= 10^5`
- `text` holds only lowercase letters and spaces.
