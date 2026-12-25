## Pattern

A running sum: keep the answer from one query to the next, and fix it only for what changed.

## Key insight

A query changes one number, so every other number's part of the sum is still right. Take the old value out if it was even, then put the new value in if it is even.

## Questions that lead there

1. Show `question`. After the first query, which numbers count towards the sum?
2. How would you answer every query with no cleverness at all? Show `rescan`, then step through it.
3. In each row of the grid, how many numbers had really changed?
4. How many reads is that for 10,000 numbers and 10,000 queries?
5. Say you know the sum before a query. Which part of it is still right afterwards?
6. The changed number was even before. What is wrong with the old sum now?
7. What if it was odd before? And what decides whether the new value goes in?
8. Show `kept-sum`, then step through it. Before each step, ask which of the two values will be crossed out.
9. Name the four cases, from odd or even to odd or even. Do the two checks cover them all?

## Traps

- **Adding the new value on top of the old one.** Ask: "The number was even before too. Is its old value still in your sum?" Let them run `already-even-trap`.
- **Skipping queries that add an odd number.** Ask what odd plus odd makes. Let them run `parity-flip-trap`.
- **Not storing the new value.** The next query on the same number then starts from the wrong value. Let them run `repeated-queries-same-index`.
- **Testing for odd with a remainder of one.** In C++, Java and JavaScript a negative odd number leaves minus one. Ask what the remainder of minus three is. The test `large-random` catches it.

## Prerequisites

- Reading and changing a list by index.
- Telling even from odd with the remainder after dividing by two.
