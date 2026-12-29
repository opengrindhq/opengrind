## Pattern

Two positions and a gap: read both strings together, always move the one that is behind, and remember each combination already answered.

## Key insight

Only a number can put a string ahead, so the places it is ahead by are all unknown letters. The rest of the match depends only on the two positions and the gap.

## Questions that lead there

1. Show `question`. What does the 3 tell you about the original, and what does it not tell you?
2. How many ways can you read the digits 12? And three digits in a row?
3. What if you wrote out every reading of both strings and compared them? How many could there be for 40 characters?
4. Show `catch-up` at its start. s1 reads its 2 first. Which string should move next, and why?
5. Step through `catch-up`. The letter a falls under s1's 2. Do we need to check it against anything?
6. Can a letter ever put a string ahead? So what do we know about every purple place?
7. When do two letters have to be compared?
8. Both strings are used up. What else must be true?
9. Now the digits can be cut in two ways. Show `every-reading` and step through it. Why does the first way fail, and why does the second?
10. The same box comes up again near the end. Why can we trust the answer we had?
11. Would it be safe to remember only the two positions, without the gap?

## Traps

- **Reading a run of digits as one number.** Ask: "Could 12 be two pieces side by side?" Let them run `split-run-needed`.
- **Saying yes as soon as both strings are used up.** Ask how long each original is. Let them run `digit-totals-differ`.
- **Comparing letters only with letters.** A letter must also be able to fall inside the other string's number. Let them run `example-3`.
- **Letting only s1 go first when the two are level.** If s1 has a letter next and s2 has a digit, s2 has to go. Let them run `example-1`.
- **Leaving the gap out of what is remembered.** The same two positions can come up with different gaps. Ask them for two cuts of one run of digits that stop at the same digit but cover different lengths.

## Prerequisites

- Recursion that tries each choice in turn.
- Remembering the answer to a call by its arguments.
- Reading a number from the digits of a string.
