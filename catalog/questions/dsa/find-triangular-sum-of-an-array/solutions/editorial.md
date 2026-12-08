## Recurse into the values above

Each entry in the last round is built from two entries one round up, and those from two more, and so on. The recursion computes each one from scratch, with nothing saved. Every level doubles the work, so the number of calls is about 2^n. It is correct, but it is far too slow for a list of 1000 digits. O(2^n) time, O(n) space.

## Shrink one array in place

Keep one array. In each round, go from left to right and store (nums[i] + nums[i + 1]) mod 10 in nums[i]. Going left to right means nums[i + 1] is still the old value when nums[i] is written, so every pair is read before it is changed. After the round, the last entry is no longer needed, so the array is one shorter. Repeat until one entry is left. There are n - 1 rounds, each with at most n - 1 pairs. O(n^2) time, O(1) extra space.

## Walkthrough

Take 4, 9, 2. Round one: the first pair gives (4 + 9) mod 10 = 3, which is stored at index 0. The second pair gives (9 + 2) mod 10 = 1, stored at index 1. The array now reads 3, 1, and its last entry is dropped. Round two: (3 + 1) mod 10 = 4. The answer is 4.
