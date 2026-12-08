## Pattern

Counting how often each of a small, fixed set of values appears, in one pass.

## Key insight

The letters have a fixed order, so a letter's offset from `a` is a ready-made slot. One pass that adds one to a slot per character gives every count, and the slots nobody uses stay at zero.

## Questions that lead there

1. Count the letters for one fixed letter, such as `a`. How many passes over the string would the whole alphabet need?
2. Can one pass over the string update several counts at once?
3. Given a character, how could you find its slot without searching?
4. What should a slot hold for a letter that never shows up?

## Traps

- **Missing the last letter of the alphabet.** Ask: "Which letters does your loop reach?" Let them run `zebra`.
- **Counting each letter once.** Ask what the answer should show when a letter repeats. Let them run `banana`.
- **Counters too small for a long string.** Ask what the largest count can be, and how many values one byte can hold. Let them run `all-z`.
- **Returning only the letters found.** The list always has 26 numbers. Let them run `two-same`.

## Prerequisites

- Strings as sequences of characters, and reading them one at a time.
- Character codes, and turning a letter into a number by subtracting another letter.
- Arrays with a fixed size, indexed by number.
