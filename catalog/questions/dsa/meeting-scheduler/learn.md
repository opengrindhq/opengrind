## Pattern

Two pointers, one through each sorted list, where each step drops the slot that ends first.

## Key insight

When the shared part is too short, the slot that ends first is finished. Every later slot of the other person starts only once it is over.

## Questions that lead there

1. Show `question`. Pick one black bar and one blue bar. When are both people free?
2. How long is that, in terms of the two starts and the two ends? When does the meeting fit?
3. How would you find the earliest meeting with no cleverness at all? Show `every-pair`, then step through it.
4. The first row already found a fit. Why couldn't we stop there?
5. How many pairs is that with ten thousand slots each?
6. What could we do to the two lists first, so that the earliest slots come first?
7. Show `walk`, and go to its first step. The two boxed slots share too little. Which one ends first?
8. Where can the second person's next slot start? Can the slot that ended first reach it?
9. So which slot can you drop, and which must you keep? Step through the rest of `walk`.
10. What if both slots end at the same minute?
11. Here the first fit is the answer. Why, when in `every-pair` it was not?

## Traps

- **Walking the lists as given.** Ask what order the slots come in. Let them run `unsorted-inputs`, then `example-4`.
- **Asking for more than the duration.** Ask whether a slot exactly as long as the meeting is enough. Let them run `exact-fit`.
- **Dropping the slot that starts first.** Ask: "Which of the two is still open to meet the next one?" Let them run `example-3`.
- **Stopping at the first fit among all pairs.** Ask whether a later pair could start earlier. Let them run `example-4`.

## Prerequisites

- Sorting a list of pairs by its first number.
- The larger and the smaller of two numbers, with max and min.
- Moving an index through a list with a while loop.
