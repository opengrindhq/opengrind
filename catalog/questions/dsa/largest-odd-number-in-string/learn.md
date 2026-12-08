## Pattern

Read the string from one end and stop at the first place where the answer is settled.

## Key insight

A piece is odd when its last digit is odd. The string has no leading zero, so the longest piece that starts at the front and ends at an odd digit is the largest odd piece. The right end of that piece is the last odd digit in the string.

## Questions that lead there

1. What decides whether a piece is odd? Which digit matters?
2. Compare two odd pieces that end at the same digit. Which one is bigger?
3. Which odd digit gives the longest piece that starts at the front?
4. If you scan from the right, when can you stop?
5. Why can a shorter piece never beat a longer one here?
6. What do you return when there is no odd digit at all?

## Traps

- **Taking only the odd digit.** Ask: "Is 9 bigger than 13579?" Let them run `ascending-odds`.
- **Cutting at the first odd digit.** Ask whether a later odd digit can end a longer piece. Let them run `best-inside`.
- **Forgetting the empty answer.** Ask what to return when every digit is even. Let them run `all-twos`.

## Prerequisites

- Indexing into strings and slicing them.
- Comparing numbers by their digit count first, when there are no leading zeros.
