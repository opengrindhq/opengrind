## Find each value's partner by search

Sort the values by their size, ignoring sign, so the smallest comes first. Take the smallest value left. It must be the first half of a pair, so look for twice its value among the values left. If that value is there, remove both. If not, the answer is false. Keep going until nothing is left.

This is correct. The second half of a pair is always larger in size than its first half, so the value of smallest size cannot be a second half. Its partner is forced to be twice its value. (Zero pairs with another zero.) But each search scans the list again, which makes the whole run O(n²) time. Space is O(n).

## Count the values and pair them up

Counting avoids the repeated searches. Count how many times each value appears. Then go through the distinct values from smallest size upward. For a value with count `c`, each of its `c` copies must be the first half of a pair, so the double must appear at least `c` times. Take those `c` copies of the double away, and move on.

Going by size matters. A value's double is always larger in size, so when you reach a value, every smaller value that could have used it has already been handled. Going by plain value would start with the most negative value, treat it as a first half and look for an even more negative double, when it is really the second half of a pair. That is the usual mistake.

On `[1, 8, 4, 2]`, the sizes are 1, 2, 4, 8. The count for 1 is 1, and 2 has one copy, so 2 is taken. The count for 4 is 1, and 8 has one copy, so 8 is taken. Nothing is left, so the answer is true.

Sorting the distinct values takes O(n log n), and the counting and pairing takes O(n) more. Space is O(n).
