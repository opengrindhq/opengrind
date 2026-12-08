## Backtrack over which group takes each number

Sort the numbers largest first. Keep a running sum for each of the k groups. Place the next number into a group that still has room for it, then recurse on the rest. If the recursion fails, take the number back out and try the next group. Groups that have the same sum are interchangeable, so only one of them needs to be tried.

This is correct. Its worst case tries about k^n placements, so how fast it finishes depends on the numbers. At 16 numbers the tests here finish, but the count grows fast with more numbers.

## One flag per subset

Write the target as the total divided by k. For each subset of the numbers, its sum is known. Mark the empty subset as reachable. From any reachable subset, look at its running total modulo the target: that is how much the open group already holds. Any number that is not yet in the subset can be added when that running total plus the number is at most the target. The new, larger subset is then reachable.

The answer is yes when the full set is reachable. Each subset is marked once and checked against at most 16 numbers, so the time is O(2^n · n) and the space is O(2^n). For 16 numbers that is about a million steps.

Take `[4, 4, 6, 2, 2, 2]` with `k = 2`. The target is 10. Line the numbers up as 4, 6, 4, 2, 2, 2. The running total reaches 10 after the first 4 and 6, which closes the first group. Then 4, 6, 8 and 10 close the second. Every step stays within the target, so the full set is reachable and the answer is yes.
