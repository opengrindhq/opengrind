## Pattern

Keep the longest palindrome at the front of the string and mirror the rest. Find it by matching the string along its own reverse, with a prefix table.

## Key insight

A front of the string is a palindrome exactly when it equals its own reverse. The reversed string ends with the reverse of every front. So we want the longest front that is also the end of the reversed string.

## Questions that lead there

1. Show `question`. You may add letters only in front. Which letters can stay as they are, without new partners?
2. So what do we want to be as long as possible?
3. How would you find it with no cleverness at all? Show `every-front`, then step through it.
4. For 50,000 letters, how much is read again and again?
5. Write the string backwards. Where in it is the reverse of each front? Show `under-reverse`, then step through it.
6. What does it mean when a row agrees all the way to the right edge?
7. Match the front along the reverse. When a letter differs, what do you already know about the letters just matched?
8. Which shorter front could still fit there, and where could you look that up? Show `slide`, then step through it. Stop at the red letter and ask what is kept.
9. What does the last number in the table tell you?

## Traps

- **Looking only at odd-length palindromes.** Ask whether the middle of a palindrome can fall between two letters. Let them run `even-palindrome-trap`.
- **Starting over after a mismatch.** Ask which of the matched letters can still start a match. Let them run `one-letter-over`.
- **Leaving out the separator.** Ask how long a match can grow when the string runs straight into its reverse. Let them try "aaba" by hand: the match grows to 5 letters, more than the string has.
- **Mirroring the whole string.** Ask which letters already have partners. Let them run `example-1`.

## Prerequisites

- Palindromes, and how to check one from both ends.
- Prefixes and suffixes of a string.
- Helpful, not needed: matching a pattern in a text with a prefix table.
