## Pattern

Split the work: try every count from each list, find the best pick of each list with a monotonic stack, then merge the two picks greedily.

## Key insight

Once the counts are fixed, each list has one best pick, and it can be found without looking at the other list. A bigger digit takes smaller ones off the end while there are digits to spare. Two picks weave best by comparing all that is left of both, not only the next digit.

## Questions that lead there

1. Show `question`. Two numbers have the same length. How do you tell which is larger?
2. How would you solve this with no cleverness at all? Show `every-pick`, then step through it.
3. Look at the second step again. Why could that pick never win? So which picks matter once the counts are fixed?
4. Forget the second list. You must take 2 of these 4 digits. How many can you drop?
5. Reading from the left, a bigger digit comes. What can it do to the smaller ones just before it? Show `one-list`, then step through it.
6. Why does the 2 stay when we take 3 digits? What if digits are still to spare at the end?
7. Now both picks are ready and every digit is used. Which one goes first? What if the next two are equal? Show `next-digit-only`, then step through it.
8. What should we have looked at to see the 9 coming? Show `whole-rest`, then step through it.
9. How many digits should each list give? Can you tell in advance? Show `every-split`, then step through it.
10. What is the smallest count the first list can give? What does one split cost, and how many are there?

## Traps

- **Comparing only the next digit.** Ask: "Both next digits are 6. What comes after each?" Let them run `tie-tails-trap`.
- **Taking as much as possible from the list that starts bigger.** Ask: "The 9 is good. Is the 1 behind it?" Let them run `start-bigger-trap`.
- **Dropping more digits than there are to spare.** Ask: "How many must still be left at the end?" Let them run `increasing-lists`.
- **Taking off only one digit.** Ask: "Is the new digit bigger than the one before that, too?" Let them run `example-4`.
- **Dropping equal digits.** Ask: "What does swapping a 9 for a 9 gain, and what does it cost?" Let them run `value-limits-nines`.
- **Not cutting the pick to its count.** Ask: "What if no digit is ever bigger than the one before?" Let them run `decreasing-lists`.

## Prerequisites

- A list used as a stack: adding and taking off at the end.
- Comparing two lists from left to right.
