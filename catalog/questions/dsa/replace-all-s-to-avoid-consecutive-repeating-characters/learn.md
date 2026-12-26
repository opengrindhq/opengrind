## Pattern

Greedy, one pass: give each blank a value that is safe beside its neighbours, and never go back to change it.

## Key insight

A mark has at most two neighbours, and each rules out one letter at most. So among a, b and c, one letter is always left, whatever was filled before.

## Questions that lead there

1. Show `question`. What makes a result invalid?
2. Call each question mark a mark. How would you find a valid result with no cleverness at all? How many fillings is that for 10 marks?
3. Look at one mark only. Which characters can rule out a letter for it?
4. How many letters can they rule out, at most? So how many letters do you need to try?
5. Show `one-mark`, then step through it. Before the last step, ask which letter the mark takes.
6. Does that depend on what the earlier marks took? What does it say about going back to change one?
7. Show `fill`, then step through it. At the first mark, the character after it is still a mark. Why can we ignore it?
8. At the second mark, what does the character before it hold now?
9. Pick any two neighbours in the result. Which of them made sure they differ?
10. What goes wrong if the neighbours are read from the given string? Show `given-string`, then step through it.

## Traps

- **Reading only the character before the mark.** Ask: "What if the character after the mark is already a letter?" Let them run `left-only-trap`.
- **Trying only a and b.** Ask what a mark takes when its neighbours are a and b. Let them run `forced-c`.
- **Reading neighbours from the given string.** Ask what the character before the second mark holds once the first is filled. Let them run `two-marks`.
- **Reading past the end of the string.** Ask what comes after a mark that is the last character. In Python and Java, reading it stops the program. Let them run `marks-at-ends`.

## Prerequisites

- Walking a string by index.
- Reading the characters before and after a position without going past an end.
