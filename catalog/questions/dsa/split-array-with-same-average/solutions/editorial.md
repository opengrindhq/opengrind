## Try every split

Put each number into group A or group B, and compare the two averages. A split works exactly when the sum of A, times the count of all numbers, equals the total times the count of A. That is a whole-number test, so no division is needed.

There are 2^n ways to split n numbers, and each one takes O(n) to check. That is O(2^n · n) time and O(n) space. With 30 numbers it is about a billion splits, so it is too slow for the largest inputs.

## Subset sums by size

Let `total` be the sum of all the numbers. If a group of k numbers has the same average as the whole list, its sum must be `k · total / n`. So the only job is to find a group of k numbers whose sum hits that target exactly.

Only sizes up to half the list need checking. The other group has the rest of the numbers, and its size is n − k, so a split with a large group is also a split with a small group.

For each size, keep the set of sums that a group of that size can reach. Start with the empty group, and read the numbers one at a time. Each number either joins a group of size k − 1 or stays out. Go through the sizes from large to small, so a number is never used twice.

On `[2, 9, 4, 7]`, the total is 22 and n is 4. For k = 1, 22 is not divisible by 4, so there is no target. For k = 2, the target is 22 · 2 / 4 = 11, and 2 + 9 = 11, so the answer is true.

The table has up to 16 rows (sizes 0 to 15) and up to 3 × 10^5 columns. Each number updates every row, so the work is O(n² · S) time, where S is the total, and the table takes O(n · S) space. Python can keep each row as one big integer, so a shift and an or update a whole row at once.
