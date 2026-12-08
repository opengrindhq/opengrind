# Three Consecutive Odds

We need three odd numbers in a row, with nothing even between them. An even number breaks any run.

## Try every triple

Try every set of three positions, and check whether they are next to each other and all odd. The loops visit about n^3 / 6 triples, so the time is O(n^3). The space is O(1). With n up to 1000 this still finishes within the limits, but it does far more work than needed.

## Keep a running count

Walk the array once and keep a count of how many odd numbers in a row you have just passed. An odd number adds one to the count. An even number resets the count to zero. The moment the count reaches three, return true. If the walk ends first, return false.

This reads each number once, so the time is O(n) and the space is O(1). Only the current run matters, so nothing else needs to be kept.

## Walkthrough

Take the array [5, 3, 8, 7, 9, 2, 1]. The count goes 1, 2 at the 5 and the 3. The 8 is even, so the count resets to 0. Then 7 and 9 bring it to 2, and the 2 resets it. The 1 gives 1 and the walk ends. The count never reaches 3, so the answer is false.
