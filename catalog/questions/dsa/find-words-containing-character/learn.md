## Pattern

Scanning a list once and keeping the positions of the items that pass a yes-or-no test.

## Key insight

Each word needs only one answer: does it contain the letter? Once you have that answer for a word, you can move on, so the work is one look at each word. The result is a list of positions, not a single answer, so no match should be dropped.

## Questions that lead there

1. For one word, what is the smallest piece of work that tells you whether the letter is in it?
2. Where in a word can the letter sit?
3. Does a word need to contain the letter more than once to count?
4. If three words match, how many indices should you return?
5. What does the result look like when no word matches?

## Traps

- **Looking only at the first letter.** Ask where the letter can sit in a word. Let them run `first-letter-trap`.
- **Requiring a repeat.** Ask whether one copy of the letter is enough. Let them run `repeats-trap`.
- **Stopping at the first match.** Ask what happens to the other matching words. Let them run `first-match-trap`.

## Prerequisites

- Looping over a list and keeping each index as you go.
- Knowing that a string can be searched for one of its letters.
