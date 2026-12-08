## Pattern

Letter-by-letter mapping: each output character depends only on the input character at the same place.

## Key insight

The new letter depends only on whether the old letter is a vowel and where it sits in the alphabet. Because `a` is a vowel (it moves forward) and `z` is a consonant (it moves back), no letter ever steps off either end, so the wrap never fires. Nothing has to be remembered between letters.

## Questions that lead there

1. Does the new value of one letter depend on its neighbours?
2. Which letters are vowels, and is your list complete?
3. Which way does each kind of letter move?
4. If you step forward from z or back from a, where do you land?
5. How much work does one letter need?

## Traps

- **Missing a vowel.** Ask: "Which letters did you list as vowels?" Let them run `single-u`.
- **Applying the wrap first.** Ask: "Which rule should a follow?" Let them run `az-pair`.
- **Moving z forward.** Ask: "Is z a vowel?" Let them run `single-z`.
- **Stepping back from a.** Ask: "Is a a vowel?" Let them run `all-a-run`.

## Prerequisites

- Reading a string one character at a time.
- Turning a letter into a number (its character code) and back again.
