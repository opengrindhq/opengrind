Some letter keys on a keyboard are broken. All the other keys still work.

You are given a sentence, `text`, and a string, `broken_letters`, that lists the broken keys. The words in `text` are separated by single spaces.

A word can be typed only if none of its letters is a broken key. Return how many words in `text` can be typed.

<figure data-figure="question"></figure>

If the same word appears more than once, count it each time. `broken_letters` may be empty, and then every word can be typed.

## Constraints

- `1 <= text.length <= 10^4`
- `0 <= broken_letters.length <= 26`
- `text` is words of lowercase English letters separated by single spaces, with no leading or trailing space.
- `broken_letters` holds distinct lowercase English letters.
