## Pattern

Dynamic programming over a string, with one count for each possible last letter.

## Key insight

Put the new letter on the end of every string so far, the empty one included. That makes every string ending in that letter, the old ones too. So the total replaces the letter's old count.

## Questions that lead there

1. Show `question`. Both rows spell the same string. How many times does it count?
2. How would you list every string, one letter at a time? Show `collect`, then step through it.
3. How big does that set get for 2,000 letters?
4. Go back to the last two steps of `collect`. What do the orange strings have in common?
5. Show `last-letters`, then step through it. What does the new row for c hold that the old one held?
6. So what can you do with the old row?
7. Can one string be in both rows that are left?
8. If you only want the answer, do you need the strings in a row, or something smaller?
9. Show `counts`, then step through it. Where does each new count come from, and why one more?
10. What happens to a letter's old count when the letter comes back?

## Traps

- **Doubling for every letter, repeats or not.** Ask: "Which strings did the second a make that you had already?" Let them run `repeat-trap`.
- **Adding the total to the old count.** Ask: "Where were the old strings already counted?" Let them run `two-equal`.
- **Taking away the wrong count.** Some keep one running count, double it, and take away the repeats. The count to take away is the one from before the earlier copy of the letter, not after it. Let them run `two-equal`.
- **Leaving out the empty string's one.** Ask what a single letter is added to. Let them run `example-3`.
- **Counting the empty string in the answer.** Ask what the total stands for at the very end. Let them run `example-3`.
- **No modulus.** Ask how big the count gets with 2,000 letters. Let them run `random-large`.

## Prerequisites

- Sets, and why a set keeps one copy.
- An array of 26 counts, one for each letter.
- Working modulo a number while adding.
