## Pattern

Build the answer one letter at a time, and keep the best result for each possible last letter.

## Key insight

Only the last letter of an ideal string decides which letters may come next. So for each letter of the alphabet, one number is enough: the best length of an ideal string that ends with it.

## Questions that lead there

1. When you add a letter to an ideal string, what must you check about the letter before it?
2. Two strings end with the same letter and have the same length. Do they differ for the next letter?
3. So what do you really need to store, and how many numbers is that?
4. When a letter arrives, which stored numbers can it extend?
5. Does the letter itself count, if the string before it is empty?

## Traps

- **Taking the first letter.** Ask what happens if you keep the first letter and a longer run later cannot follow it. Let them run `first-letter-trap`.
- **A gap of exactly k.** Ask whether a gap equal to k is allowed by the statement. Let them run `far-pair`.

## Prerequisites

- Subsequences: deleting letters while keeping the order.
- Storing a best value per key in an array of fixed size.
- Why a greedy choice can give a wrong answer, and how to test one with a small case.
