## Pattern

A difference array: look at the changes between neighbors, because a move on a range alters only the two changes at its ends.

## Key insight

Every move is one unbroken run, so it has two ends. The size of each change between neighboring needs, with zero before the first and after the last, counts the runs that begin or end there. Add up the sizes and halve.

## Questions that lead there

1. Show `question`. How far does each entry have to move, and which way?
2. Which entries could share one move, and what stops the sharing?
3. How would you do it by hand, one move at a time? Show `runs`, then step through it.
4. How long would that take if one entry had to go from 1 to 100,000,000?
5. Look at the finished picture. How many ends does each move have?
6. The need goes from 1 to 3 between two neighbors. How many runs must begin there?
7. It goes from 3 to −1. How many runs end, and how many begin?
8. So what does the size of a change tell you? Show `count-ends`, then step through it.
9. Any move you like: how many of the changes can it alter, and by how much? What does that say about the fewest moves?
10. Every run has one end where the need rises. Could you add only the rises? Show `last-end-missed`, then step through it.

## Traps

- **Forgetting the change after the last entry.** Ask: "Your last entry has to go down. Where does that run end?" Show the last picture, where the count stops too soon. Then let them run `rise-then-fall`. The walk that adds only rises returns 1 there, and the answer is 2.
- **Giving every entry its own moves.** Ask whether neighbors going the same way can share. Let them run `example-1`: adding up the sizes of the needs gives 4, and one move is enough.
- **Adding the most any entry must go up to the most any entry must go down.** Ask whether two entries that must rise can share a move across one that must drop. Let them run `example-3`: that rule gives 4, and the answer is 6.
- **Leaving out the halving.** Each move is then counted at both of its ends. Let them run `example-1`: it gives 2 for one move.
- **A 32-bit total in C++ or Java.** Ask how large the total can get with 100,000 changes. Let them run `alternating-long`.

## Prerequisites

- Arrays and a single pass over them.
- Negative numbers and absolute values.
