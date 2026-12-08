## Pattern

Find the nearest special number to a given number, where the special numbers are the palindromes. Most of them are far away, so check only the few that can be nearest.

## Key insight

A palindrome is fixed by its left half. Changing the left half by one step, then mirroring, gives the nearest palindromes on either side. The only exceptions are at powers of ten, where the length changes, so two extra candidates cover them.

## Questions that lead there

1. How is a palindrome decided by its digits? Which part do you need to choose?
2. If you copy the left half onto the right, where does the result sit relative to the input?
3. Could the nearest palindrome use a half that is one more or one less than the input's half?
4. What happens near a number like one thousand, where the length of the mirror changes?
5. Which candidates are left to compare, and which one wins on a tie?

## Traps

- **Stopping at one mirror.** Ask: "If the mirror lands on the input itself, is there another candidate?" Let them run `carry-case`.
- **Missing the powers of ten.** Ask: "Could a palindrome one digit shorter be the nearest?" Let them run `ten-tie`.
- **Tie-breaking.** Ask: "When two palindromes are equally close, which one does the statement return?" Let them run `ten-tie`.
- **The input is a palindrome.** Ask: "Is the input allowed as its own answer?" Let them run `palindrome-input`.
- **Forgetting that zero is a palindrome.** Ask: "What are the palindromes next to 1?" Let them run `one`.

## Prerequisites

- Strings and string reversal.
- Absolute difference and comparing with a tie-break.
- Integer limits for 18-digit values.
