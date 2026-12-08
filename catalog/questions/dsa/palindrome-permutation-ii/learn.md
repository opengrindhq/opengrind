## Pattern

Build a palindrome from its left half, then mirror it.

## Key insight

A palindrome is fixed by its left half and at most one middle letter. Letters must come in pairs, with at most one spare, so the letter counts decide whether any palindrome exists.

## Questions that lead there

1. Which letters can sit in mirrored pairs? How many letters are left with no partner?
2. A palindrome has a left side and a right side that mirror it. What must the counts look like?
3. What happens to the letter with no partner when the word has an odd length?
4. If a letter appears four times, how many copies can go into the left half?
5. Do two copies of the same letter give two different halves?

## Traps

- **Forgetting the middle letter.** Ask: "Where does the unpaired letter go?" Let them run `odd-length-pair`.
- **Repeated copies.** Ask: "Does choosing either copy of a letter change the answer?" Let them run `repeated-half`.
- **Too many spare letters.** Ask: "How many letters can be left over for a palindrome?" Let them run `two-odds`.

## Prerequisites

- Counting letters in a string.
- Building arrangements with recursion, without repeating one.
