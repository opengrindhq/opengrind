A text holds lowercase letters and spaces. You get the text and two indices, `start` and `end`. The substring is the part of the text from `start` up to, but not including, `end`.

Words are runs of letters separated by spaces. Several spaces in a row count as one separator, and spaces at either end of the substring don't make words.

Return a list. Its first item is the number of words in the substring, written in digits. After that, list each word that appears more than once in the substring, once each, in alphabetical order. Words that appear only once are left out. Words match only when they are spelled the same, so `ab` and `abc` are different words.

## Constraints

- `0 <= start <= end <= text.length <= 10^5`
- `text` holds only lowercase letters and spaces.
