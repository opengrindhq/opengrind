## Try every group of numbers

Each number is either kept or skipped, so there are 2 to the power of `n` groups. Write a loop over every group, one bit per number, add up the numbers in the group, and answer `true` the moment one of them adds up to `k`. Otherwise answer `false` at the end.

This is correct, and with `n` at most 20 the brute force has about a million groups. But each group takes up to 20 steps to add up, so the work is O(2^n * n) time. On a large input with no answer, that is tens of millions of steps, which is too slow in the time limit.

## Track which sums can be reached

Make a table with one entry for each sum from 0 to `k`. Mark only sum 0 as reachable. Then go through the numbers one at a time. For each number `x`, a sum `s` becomes reachable if the sum `s - x` was reachable before this number was considered. Going through the table from `k` down to `x` means each entry is read before it is changed by the same number, so no number is used twice.

Take the first example, `nums = [2, 3, 7, 8]` with `k = 11`. After 2, the reachable sums are 0 and 2. After 3, they are 0, 2, 3 and 5. After 7, they add 7, 9, 10 and 12, but 12 is past `k`, so 7, 9 and 10 are kept. After 8, the sum 11 becomes reachable from 3 plus 8. The answer is `true`.

The time is O(n * k), which is at most 20 * 2000 steps. The space is O(k) for the table.
