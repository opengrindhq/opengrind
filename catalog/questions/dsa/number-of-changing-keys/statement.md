You get a string `s`, the letters a user typed, in order. A small letter and its capital are typed with the same key, so `x` and `X` share a key. Keys such as Shift and Caps Lock don't count.

The user switches keys when a letter is on a different key from the letter typed just before it. Return the number of switches.

<figure data-figure="question"></figure>

The first letter has no letter before it, so it is never a switch. A string of one letter gives `0`.

## Constraints

- `1 <= s.length <= 100`
- `s` has only uppercase and lowercase English letters
