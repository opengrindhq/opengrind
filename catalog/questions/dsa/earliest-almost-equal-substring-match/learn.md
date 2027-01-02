## Pattern

Fixed-length windows checked from both ends, with match lengths worked out ahead by the Z-function.

## Key insight

If only one letter of a window differs, reading from the left and reading from the right stop at that same letter. So a window fits when the two match lengths add up to at least the pattern's length less one.

## Questions that lead there

1. Show `question`. What makes a piece of `s` almost equal to the pattern? Does an identical piece count?
2. How would you check one start? When can you give up on it?
3. Show `every-start`, then step through it. Which letters of `s` are read more than once?
4. What would you need to know to jump straight to the first difference at a start?
5. Join the pattern, a `#` and `s`. What does it mean that 3 letters from some position agree with the front of this line?
6. Inside an earlier match, the letters are a copy of the front. What does that tell you about a position in it? Show `fill`, then step through it.
7. When can you copy the twin's number as it is, and when must you read on?
8. Show `skip-front`, then step through it. What is still read letter by letter? When is that slow?
9. After the one letter that differs, all the rest must agree. From which side could you count those letters?
10. How do you get the numbers from the right with the method you already have? Show `backwards`, then step through it.
11. If one letter differs, what do the two numbers add up to? And if two differ? Show `both-ends`, then step through it.

## Traps

- **Wanting exactly one difference.** An identical window is almost equal too. Let them run `exact-first`.
- **Copying the twin's number without a cap.** Ask: "How many letters of the box are left? What do you know after that?" Let them run `two-wrong-letters`.
- **Looking up the right-hand number at the window's first letter.** It belongs to the last one. Let them run `change-first`.
- **Reversing the text but not the pattern.** Ask which letter of the pattern a backwards reading meets first. Let them run `exact-late`.
- **Leaving out the last start.** The last window ends at the last letter. Let them run `change-last`.

## Prerequisites

- Comparing a pattern with a window of a string, letter by letter.
- Turning an index round when a string is reversed.
- Helpful: the Z-function on its own, for finding exact matches.
