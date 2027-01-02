You are given two strings, `str1` and `str2`. Join them in the order that has the longer overlap.

- The **first overlap** is the longest suffix of `str1` that is also a prefix of `str2`.
- The **second overlap** is the longest suffix of `str2` that is also a prefix of `str1`.

An overlap can be as long as the whole shorter string, and it can be empty, with length 0.

<figure data-figure="question"></figure>

If the first overlap is at least as long as the second, return `str1 + str2`. Otherwise return `str2 + str1`. Both strings are joined whole: the overlap is not merged, so its letters appear twice.

## Constraints

- `1 <= len(str1) <= 10^5`
- `1 <= len(str2) <= 10^5`
- Both strings use only ASCII characters. Upper and lower case letters are different, and a space counts as a character.
