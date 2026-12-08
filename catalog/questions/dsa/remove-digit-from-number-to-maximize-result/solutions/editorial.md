## Try every removal

Each place where the digit appears gives one candidate: the number with just that digit taken out. Build every candidate and keep the largest.

All candidates have the same length, so comparing two of them from the left, one digit at a time, gives the same answer as comparing their values. There are at most `n` candidates, and each takes `O(n)` to build and compare: O(n²) time, O(n) space. At 100 digits that is only a few thousand steps, so this is fast enough for the limits.

## Remove the first rise, else the last

Scan from the left. Look at each chosen digit and the digit right after it.

If a chosen digit is followed by a bigger digit, remove the chosen one and stop. The bigger digit slides into its place, so the result gets bigger at the first place where it changes. Any removal further right leaves the chosen digit where it is, which is smaller at that place. So the first such digit is the best.

If no chosen digit is followed by a bigger digit, removing the last chosen digit is best. Removing an earlier one would pull up a digit that is no bigger, and the digits in front would get smaller or stay the same.

Take `7272` with the digit `2`. The first 2 sits at position 1, and the 7 after it is bigger. Removing it leaves `772`. The walk stops there.

One pass finds the answer, and building the result takes one more pass: O(n) time, O(n) space.
