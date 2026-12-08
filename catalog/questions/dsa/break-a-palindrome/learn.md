## Pattern

Make one change to a palindrome, so it stops reading the same both ways, and choose the change that gives the smallest word.

## Key insight

The first position where the word can get smaller decides the order. A change in the first half also breaks the mirror, so you only need to look at the first half, from the left, for the first letter above a.

## Questions that lead there

1. If you change one letter, which other letter must it stop matching? Where is that letter?
2. Which change makes the word smallest? Does its position matter more than its letter?
3. Does a change in the second half ever matter, given that the second half mirrors the first?
4. What if every letter in the first half is already a? Which change still breaks the palindrome?
5. What happens to a word of length one?

## Traps

- **Scanning the whole word.** Ask: "Does a change in the second half still break the mirror?" Let them run `middle-trap`.
- **Keeping the same letter.** Ask: "Is the word different after your change?" Let them run `two-as`.

## Prerequisites

- Strings as sequences of letters, and comparing them in alphabetical order.
- Palindromes, and how a word's mirror positions are paired.
