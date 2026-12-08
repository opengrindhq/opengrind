## Scan for each value

Take each value at its first position. Count how many times it appears in the whole array, then add its non-empty subsequence count. Finding the first position and the count both scan the array, so with 100,000 elements this is O(n^2) time and O(1) extra space.

## Count each value, then combine

Count the occurrences of every value in one pass with a hash map. For a value that appears c times, pick any set of its positions. Each non-empty set is one subsequence, and there are 2 to the power c sets in all, so subtract the empty set and get 2 to the power c minus 1. Subsequences built from different values never coincide, so the totals simply add. Every step is taken modulo `10^9 + 7`.

Walk through example-1, `arr = [1, 2, 1, 2, 2]`. The value 1 appears twice, giving 2 to the power 2 minus 1 = 3: the subsequences [1], [1] and [1, 1]. The value 2 appears three times, giving 2 to the power 3 minus 1 = 7. Total 3 + 7 = 10.

Complexity: one pass to count, then one loop per distinct value that doubles the power c times. The loops add up to n steps, so O(n) time overall, and O(n) space for the map.
