## Sort the array and measure runs of even numbers

One strategy is to sort `nums` in ascending order. Once sorted, identical numbers form contiguous groups. We can scan the sorted array and count the length of each contiguous run of even numbers, skipping any odd numbers.

Whenever an even run has a count strictly greater than our best count so far, we update both the best count and the best value. Because elements are visited in ascending order, if a later even number has an equal frequency, its value is strictly greater and will not replace the earlier, smaller value.

Sorting takes O(n log n) time and the subsequent linear pass takes O(n) time. Extra space is O(1) or O(n) depending on whether the sort is performed in place.

## Count frequencies with a map

A more direct approach uses a hash table. Iterate through `nums` and count the frequency of each even number, ignoring odd numbers.

After counting, iterate over the keys of the table. Maintain `best_val` initialized to -1 and `best_count` initialized to -1:
- If an even number has a frequency strictly greater than `best_count`, update `best_val` and `best_count`.
- If an even number ties `best_count` but has a smaller numeric value, update `best_val`.

Walk through `nums = [2, 10, 2, 8, 8, 3]`:

| Even value | Occurrences | Decision |
|---|---|---|
| 2 | 2 | `best_val = 2`, `best_count = 2` |
| 10 | 1 | Count 1 is less than 2, ignore |
| 8 | 2 | Count 2 ties best, but 8 > 2, ignore |

The answer is 2.

Building the hash map requires a single pass over `nums` taking O(n) time. Inspecting the distinct even numbers takes at most O(n) time. The space complexity is O(n) to store counts in the hash map.
