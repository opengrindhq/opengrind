## Pattern

Fix the split, group the pieces on each side by their set of letters, and multiply the sizes of matching groups.

## Key insight

As a piece grows, its set changes only when it meets a letter for the first time. So each side of a split has at most 26 different sets, however long the string is.

## Questions that lead there

1. Show `question`. Where are the two pieces if the split is in the middle, and do they use the same letters?
2. How would you count with no cleverness at all? Show `every-triple`, then step through it.
3. How could you hold a set of letters so that comparing two sets is one operation?
4. How many triples does a string of 5,000 letters have, roughly?
5. Fix where the right piece starts, and let it grow. When does its set change, and when does it stay?
6. How many times can it change? Show `right-groups`, then step through it.
7. How many ends share one set? How do you get that from two positions?
8. What does the left piece do as it grows the other way?
9. Three left starts and two right ends all give the same set. How many triples is that? Show `blocks`, then step through it.
10. What happens to a group of left starts whose set the right side never has?

## Traps

- **Comparing how many different letters each piece has.** Ask whether "ab" and "cd" match. Let them run `distinct-count-trap`.
- **Adding 1 for each set both sides have.** Ask how many starts and ends share that set. Let them run `five-same`.
- **Comparing the letters with their repeats.** Ask whether "z" and "zz" use the same letters. Let them run `example-3`.
- **Remembering a letter's earliest position on the left, not the nearest to the split.** Ask which copy the left piece meets first as it grows backwards. Let them run `example-4`.
- **A 32-bit total.** Ask how large the answer gets when every letter is the same. Let them run `large-same-letter`.

## Prerequisites

- Bit operations: turning on a bit with a shift and an or.
- A hash map from a key to a small value.
- Nested loops and how to count their work.
