## Pattern

Keep a window of the string that only grows on the right, and shrinks by one from the left when it breaks the budget.

## Key insight

For a substring, the changes needed are its length minus the count of its most common letter. A window only needs to shrink when it breaks the budget, and the best length seen so far never goes down. So it is enough to track the best letter count ever seen: a window that falls behind it cannot beat the answer, and the window never has to be recounted.

## Questions that lead there

1. For each start position, how many substrings are there, and how many letters must each one check?
2. For a substring, how many changes does it need to become one letter?
3. Which letter should the changes go to?
4. If a window breaks the budget, which end should move, and how far?
5. Why is it fine to keep a best count from earlier in the string, even after the window has moved?
6. How many times can the left end move in total?

## Traps

- **Using only the current letter's count.** The best letter may appear earlier in the window, not at the new end. Let them run `duplicates-mix`.
- **Forgetting to take a letter out.** A letter that leaves the window must leave its count too. Let them run `letter-returns`.

## Prerequisites

- Counting letters with an array of 26 slots.
- Moving two indices along a string.
