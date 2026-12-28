## Pattern

Next in order: raise the last position that can grow, then make everything after it as small as possible. It is greedy, because no choice is ever taken back.

## Key insight

A change nearer the end keeps more of `s`, so the last position that can take a later letter is the one to raise. A letter fits if it differs from the two letters before it.

## Questions that lead there

1. Show `question`. What would the next string be if palindromes were allowed? Why does that one fail here?
2. How would you find the answer with no cleverness? How many strings of length `n` are there?
3. Take a long palindrome and drop its two end letters. What is left? Where does that stop?
4. So which earlier letters can a new letter clash with? Show `one-back`, then step through it. What did that check miss?
5. Two strings change `s` at different positions. Which one sorts first?
6. So which position should we try first? Show `scan`, then step through it. Why does position 6 fail?
7. Why does the scan stop at position 3 and leave positions 0 to 2 alone?
8. After that letter is raised, can anything later make the string sort before `s`? What should the rest be?
9. Show `ending`, then step through it. Why is there always a letter left to pick?
10. What if no position can change? Show `no-answer`, then step through it.

## Traps

- **Checking one letter back.** Ask what the string c, a, b becomes. Let them run `two-back-trap`.
- **Raising the first position that can grow.** Ask which change keeps more of the string. Let them run `two-letters`.
- **Keeping the old letters after the raised one.** Ask whether they are still the smallest, or even allowed. Let them run `last-letter-z`.
- **Filling the rest with only the letter a.** Ask what sits two letters back. Let them run `four-letters-carry`.
- **Returning the same string when nothing can change.** Ask what the statement wants when there is no answer. Let them run `max-for-four`.

## Prerequisites

- Dictionary order of strings of the same length.
- What a palindrome is.
- Changing a list of letters in place.
