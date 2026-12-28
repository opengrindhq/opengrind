## Pattern

A two-player game where one number describes the position. Find how far one move can shift it, and whether the other player can always shift it back.

## Key insight

Count each question mark as 4.5, the middle of 0 to 9. Any digit is at most 4.5 away from that, and the next player can always undo the shift. So with an even number of question marks, Bob wins exactly when the two halves start out worth the same. With an odd number, Alice moves last and wins.

## Questions that lead there

1. Show `question`. If there were no question marks at all, how would you know who wins?
2. How would you find the winner with no cleverness? Show `every-reply`, then step through it.
3. How many cells of one row can be red, and why?
4. So who wins when a single question mark is left and it is Alice's turn? For which counts of question marks does that happen?
5. Now take an even count, so Bob moves last. If you had to guess the value of a question mark, which number would keep every digit as close as possible?
6. Count each one as 4.5. How far can one digit move the difference between the halves?
7. Suppose the halves start out worth the same. Alice writes a 6. What does Bob write in the other half, or in the same half? Show `bob-answers`, then step through it.
8. What if the difference doesn't start at 0? What should Alice do with it? Show `alice-keeps-away`, then step through it.
9. The game always ends as its start says. Which four numbers do you need from the string? Show `two-sides`, then step through it.
10. How do you compare them without halves?

## Traps

- **Flipping the sign of the counts.** Extra question marks on the right make up for extra digits on the left. Let them run `trap-90-marks`.
- **Saying an even count is enough for Bob.** He can copy her digits, but copying only keeps the gap that was there. Let them run `example-2`.
- **Comparing the known digits only.** The halves can differ in digits and still be level, once the question marks are counted. Let them run `example-4`.
- **Dividing by two in whole numbers.** Nine halves is 4.5, and whole-number division makes it 4. Then an odd count can look level. Ask what their check says about a 4 followed by one question mark.

## Prerequisites

- One pass over a string, adding up digits and counting.
- Telling even from odd with a remainder.
- The idea of best play: a player wins if some move wins against every reply.
