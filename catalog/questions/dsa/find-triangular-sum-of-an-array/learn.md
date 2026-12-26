## Pattern

Working in place: a list that shrinks round by round, with every round written over the one before.

## Key insight

A digit is in at most two pairs, one with each neighbour. Going left to right, both are added by the time its box is written. So the new digit can take the old one's box, and one list holds every round.

## Questions that lead there

1. Show `question`. What goes in the first empty box, and what in the one after it?
2. How many rounds does a list of n digits take?
3. The last digit needs which two digits? And what does each of those need? Show `calls`, then step through it.
4. Which box in the tree is worked out twice, and who asked for it each time?
5. What happens to the number of calls when the list gets one digit longer?
6. Now go forward, round by round. How many pairs is a single digit in?
7. Going left to right, which of a digit's pairs is added first? When is the digit finished?
8. So where could the new digit be written? Show `one-row`, then step through it.
9. Look at one column of the triangle. Which of its digits does the row hold at any step?
10. What goes wrong if you go through the pairs from right to left?

## Traps

- **Forgetting the remainder.** Ask what 9 and 9 give, and what range the answer must be in. Let them run `carry-pair`.
- **Missing the last pair.** Ask whether the last two neighbours are ever added. Let them run `skipped-tail`.
- **Going right to left in one list.** Ask which value of the right neighbour the sum reads. Let them run `three-digits`.
- **Recomputing the same digits.** Ask how many calls the recursion makes for 1,000 digits. Let them run `random-large`.

## Prerequisites

- Arrays and index arithmetic.
- The remainder after dividing by 10.
