A keyboard has some letter keys that no longer work. Every other key still works.

You are given `text`, a sentence made of words. Words are separated by a single space, with no space at the start or the end. You are also given `broken_letters`, a string listing the letter keys that are broken. Each broken letter appears only once in it.

A word can be typed only if none of its letters is a broken key. Return the number of words in `text` that can be typed in full. A word that appears more than once counts each time it appears.

## Constraints

- `1 <= text.length <= 10^4`
- `0 <= broken_letters.length <= 26`
- `text` is words of lowercase English letters separated by single spaces, with no leading or trailing space.
- `broken_letters` holds distinct lowercase English letters.
