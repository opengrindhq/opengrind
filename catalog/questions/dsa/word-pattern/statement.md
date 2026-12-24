You are given a string `pattern` and a sentence `s`. Return `true` if `s` follows `pattern`, and `false` otherwise.

`s` follows `pattern` when each letter can stand for a word, so that writing out the words letter by letter gives exactly `s`:

- A letter stands for the same word everywhere it appears.
- Two different letters can't stand for the same word.
- There is one word for each letter of `pattern`: none missing, none left over.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pattern.length <= 300`
- `pattern` contains only lowercase English letters.
- `1 <= s.length <= 3000`
- `s` contains only lowercase English letters and single spaces, with no leading or trailing space.
