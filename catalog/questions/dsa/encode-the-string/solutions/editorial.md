## Shift each letter once

Each letter's new value depends only on that letter, so there is no need to compare letters with each other. Check whether the letter is a vowel (`a`, `e`, `i`, `o`, `u`). A vowel moves forward one place in the alphabet. Any other letter moves back one place. Because `a` is a vowel, it always moves forward, so the backward step never has to handle `a`. The wrap never actually fires: `z` is a consonant so it moves back to `y`, and `a` is a vowel so it moves forward to `b`. Reducing the new position modulo 26 is harmless and keeps the arithmetic safe.

Walk through `quiz`:

- `q` is a consonant, so it moves back to `p`.
- `u` is a vowel, so it moves forward to `v`.
- `i` is a vowel, so it moves forward to `j`.
- `z` is a consonant, so it moves back to `y`.

The answer is `pvjy`.

The string is read once, and each letter costs constant work. That gives O(n) time for a string of length n. The output is a new string of the same length, so the space is O(n). Nothing else needs to be remembered between letters, so no extra structure is needed.
