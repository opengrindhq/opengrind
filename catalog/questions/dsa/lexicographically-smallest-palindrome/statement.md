You are given a string `s` of lowercase letters. One change replaces any single letter with another lowercase letter.

Turn `s` into a palindrome, a string that reads the same forwards and backwards, using as few changes as possible. If several palindromes need that same number of changes, return the one that comes first in dictionary order.

To compare two strings of the same length, look at the first place where they differ. The one with the earlier letter there comes first: `abba` comes before `acca`.

If `s` is already a palindrome, return it as it is.

The picture below shows the last example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `s` has only lowercase English letters.
