## Pattern

Frequency counting: read everything once to keep a count for each item, then read it again in order and let the counts decide.

## Key insight

Whether a letter repeats depends on the whole string. Which repeated letter wins depends only on where its first copy is. Once the counts are final, one read from the front finds the winner.

## Questions that lead there

1. Show `question`. Which letters repeat here? Which of them starts first?
2. How would you check whether the first letter repeats? And if it doesn't?
3. Show `check-ahead`, then step through it. Why is it enough to check the letters after each position?
4. With only 26 letters, how many positions can be crossed out at most?
5. Could we read the string once and stop at the first letter seen before? Show `seen-twice`, then step through it.
6. Which copy did that idea go by, and which copy does the question go by?
7. What would you need to know about every letter before you choose?
8. Show `count-once` and step through the first read. When the second `h` arrives, why can't we choose `h` yet?
9. The counts are final, and two letters repeat. How do you find the one that starts first? Step through the second read.
10. What does the second read do when no letter repeats?

## Traps

- **Stopping at the first second copy.** Ask which copy decides the winner. Let them run `soonest-repeat-trap`.
- **Checking only neighbours.** Ask whether the copies of a letter must be side by side. Let them run `abab-trap`.
- **Going along the counts instead of the string.** Ask what order the counts are in, and what order the question goes by. Let them run `example-1`.
- **Reading the first letter of an empty string.** Ask what happens with no letters at all. Let them run `empty-string`.

## Prerequisites

- Reading a string from the front, by position.
- Keeping counts in a map or in a list with one slot for each letter.
