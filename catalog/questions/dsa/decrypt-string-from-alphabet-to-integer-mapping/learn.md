## Pattern

One scan from left to right, where the size of each move depends on one look ahead.

## Key insight

A code is two digits and then a hash. So at the first digit of a letter, the character two places ahead decides: a hash means a code, and anything else means a digit on its own. Read the letter, then move past every character it used.

## Questions that lead there

1. Show `question`. Which characters became the `y`, and which became the `d`?
2. The `2` in `25#4` and the `2` in `1123` look the same. Are they the same kind of letter?
3. You could replace each code with its letter, one letter at a time. How many passes over the string is that?
4. Two digits make a number from 10 to 26. Is that enough to join them? Show `joined`, then step through it.
5. If a code starts at this digit, where exactly is its hash?
6. What does that one character tell you? Show `walk`, then step through it.
7. How many places do you move after a code, and after a digit on its own?
8. Near the end of the string, the look can land past the last character. What does that mean? Show `no-hash`, then step through it.
9. In `126#`, can the `1` be mistaken for part of the code after it?

## Traps

- **Joining digits without a hash.** Ask: "Does 1123 have a hash in it? So how many letters is that?" Let them run `digits-without-hash`.
- **Moving one place after a code.** Ask: "How many characters did that letter use?" Let them run `mixed-hash-tail`. Then show the read-again picture.
- **Looking past the end.** Ask: "What is two places ahead of the last digit?" Let them run `last-single`.
- **Missing a code at the very end.** A check that stops one place too early never sees the last hash. Ask: "Which place holds the hash in 26#?" Let them run `top-code`.

## Prerequisites

- Reading a string by index.
- Turning digit characters into a number, and a number into a letter.
