## Pattern

Two pointers from both ends. While the two letters match, each pointer skips its whole run of that letter.

## Key insight

Nothing in the middle can go until the matching letters at both ends are gone. A letter left behind at one end can lose its partner at the other. So take the whole run from each end in one move.

## Questions that lead there

1. Show `question`. What must be true of the two ends before a move is allowed?
2. Do the front piece and the back piece need the same length?
3. Suppose you delete the matching letters and write out what is left. Show `new-copies`, then step through it. Which letters get written again and again?
4. If the middle never changes, what is the least you need to remember about the string?
5. How many letters should one move take? Show `too-few`, then step through it. Why can't the red letter ever go?
6. Could leaving a matching letter behind ever help? What has to happen before the letters further in can go?
7. Show `rounds`, then step through it. Before each step, where will each pointer stop?
8. What if every letter still here is the same? Show `last-letters`, then step through it. Why is it fair for the left pointer to take them all?
9. What if exactly one letter is left? Can a move delete it?
10. There is a loop inside a loop. How many times can one letter be passed?

## Traps

- **Taking one letter from each end.** Ask: "The front has three of this letter. How many can one move take?" Let them run `three-same`: it gives 1, and the answer is 0.
- **Stopping after one round.** Ask: "What are the new ends? Do they match?" Let them run `rounds-trap`: it gives 6, and the answer is 0.
- **Deleting a single last letter.** This comes from letting the outer loop run while the pointers are on the same letter. Ask: "Can one letter be both pieces?" Let them run `one-letter`: it gives 0, and the answer is 1.
- **Stopping an inner loop when the pointers meet.** Ask: "Two equal letters are left. What does one move leave?" Let them run `two-same`: it gives 1, and the answer is 0.

## Prerequisites

- Reading a string by position from both ends.
- While loops with two conditions.
