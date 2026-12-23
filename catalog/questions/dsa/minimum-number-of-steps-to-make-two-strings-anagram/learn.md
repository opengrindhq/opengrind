## Pattern

Compare two collections by how many of each item they hold, not by where each item sits.

## Key insight

Two strings are anagrams exactly when every letter appears equally often in both. So keep one count per letter, raised by s and lowered by t. A count above zero is how many of that letter t is short of. One step turns a spare letter into a missing one, so the answer is the sum of the counts above zero.

## Questions that lead there

1. Show `question`. Which letters of t could stay as they are? Which can't?
2. If you shuffled the letters of t, would the answer change?
3. How would you find out, letter by letter, what can stay? Show `pair-off`, then step through it. Why can't the second p of s use the same p of t?
4. At the end of `pair-off`, why do s and t have equally many letters without a partner? How many of them does one step fix?
5. How many comparisons could that take for 50,000 letters? What are all those scans really finding out?
6. For one letter, which two numbers tell you how many partners it gets? How many different letters can there be?
7. Show `tally`, then step through it. What does a count above zero say about t? What does a count below zero say?
8. Which counts do you add up, and what goes wrong if you add the others too?
9. Could you count only the letters of t that s never uses? Show `letter-set`, then step through it. What did the set forget?

## Traps

- **Checking only whether a letter appears.** Ask what happens when a letter is in both strings, but not equally often. Let them run `counts-matter`.
- **Comparing position by position.** Ask whether a shuffled string still has the same letters. Let them run `reorder`.
- **Adding up every difference.** Ask how many counts one step changes. Going by both signs doubles the answer. Let them run `one-letter-differs`.

## Prerequisites

- Strings, and reading them letter by letter.
- A list used as a count for each letter, found from the letter's place in the alphabet.
