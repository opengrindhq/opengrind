## Pattern

Count each letter in one reading, then compare the counts and forget the letters.

## Key insight

If all the counts are the same, they all equal any one of them. So one letter's count is the target, and each other count is compared with it once. No two other letters need comparing.

## Questions that lead there

1. Show `question`. How many times does each letter appear? What is the answer?
2. How would you count one letter with no cleverness at all? How many times would you read the string if all 26 letters appear?
3. Read the string only once. What must you keep so each letter can add to its own count? Show `count-letters`, then step through it.
4. Once the counts are done, does the order of the letters still matter?
5. How can you tell that all the counts are the same without comparing every pair? Show `check-equal`, then step through it.
6. Does it matter which letter gives the target?
7. If the length divides evenly by the number of different letters, must the counts be the same? Show `check-uneven`, then step through it.
8. Why can the check stop at the first count that differs?

## Traps

- **Checking only the length.** Ask what an even division tells you, and what it leaves open. Let them run `divisible-length-trap`.
- **Asking for at least two different letters.** Ask which count could differ when there is only one. Let them run `all-same-character-trap`.
- **Comparing letters that don't appear.** With an array of 26 counts, ask what the count is for the letter a in "xyxzzy". Let them run `example-2`.
- **Comparing only the first two counts.** Ask what happens when a third letter differs. Let them run `one-char-off`.

## Prerequisites

- Reading and updating a map from a key to a number.
- Going through all the counts in a map or an array.
