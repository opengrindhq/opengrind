## Pattern

Build an answer one piece at a time. At each step, try every choice that is allowed, follow it to the end, then take it back and try the next.

## Key insight

The first piece of a cut can be any palindrome that starts at the front. Each choice leaves a smaller string of the same kind, so the search for each choice is the same problem on less text.

## Questions that lead there

1. From the first letter, which pieces are palindromes?
2. If you pick one, what is left, and what is the same question for it?
3. Is there more than one choice at the front? What does that mean for the answer?
4. When the walk reaches the end, what has to be saved?
5. After you save it, how do you get back to try another first piece?

## Traps

- **Only the longest piece.** Ask whether a shorter palindrome at the front could also start a valid cut. Let them run `abba-trap`.
- **Matching ends.** Ask what makes a word a palindrome, besides its first and last letters. Let them run `abca-trap`.
- **Saving the current cut.** Ask what happens to a saved answer when the same list keeps changing. Let them run `all-same-short`.

## Prerequisites

- Recursion on a shorter input.
- Slicing strings and comparing a string with its reverse.
