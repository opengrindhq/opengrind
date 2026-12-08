## Check every triple of sides

Any three sides `a <= b <= c` form a triangle with a positive area when `a + b > c`. Checking every group of three is correct, and the largest perimeter among the passing groups is the answer. With 10,000 sides there are about 1.7 × 10^11 groups, so this is O(n^3) time and O(1) space. It is too slow at the limit.

## Order the sides and test from the top

Order the sides from smallest to largest. Start at the largest side, `c`, and test it with the two sides just below it, `a` and `b`. If `a + b > c`, this triple is the answer: no other triple has a larger sum, because any triple with a smaller side has a smaller total.

If it fails, the largest side can't be used with any pair below it, since those two are the closest, and the largest of them would still be too short. So the largest side is dropped and the test moves one place down.

On the example `[3, 6, 2, 3]`, the ordered list is `2, 3, 3, 6`. The test on `3, 3, 6` fails, since 3 + 3 is not more than 6. The next test is `2, 3, 3`, and 2 + 3 is more than 3, so the answer is 2 + 3 + 3 = 8.

Ordering costs O(n log n) time. The scan after that is one pass, and it uses O(1) extra space.
