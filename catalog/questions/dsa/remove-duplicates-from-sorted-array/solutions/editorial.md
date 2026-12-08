## Check the answer for each value

Walk the list. For each value, see whether it is already in the answer. If not, append it. This is correct, and it does not even need the list to be sorted. But each check walks the answer again. With k distinct values, the total work is O(n × k) time, and O(k) space for the answer.

## Compare with the last value kept

The list is sorted, so copies of a value sit next to each other. That means a value is new exactly when it differs from the last value kept. Walk the list once. Keep an answer list, starting empty. Append a value when the answer is empty or its last value is different.

On the first example, `nums = [-3, -3, 0, 5, 5, 9]`:

| Position | Value | Last kept | Action | Answer after |
|---|---|---|---|---|
| 0 | -3 | none | append | [-3] |
| 1 | -3 | -3 | skip | [-3] |
| 2 | 0 | -3 | append | [-3, 0] |
| 3 | 5 | 0 | append | [-3, 0, 5] |
| 4 | 5 | 5 | skip | [-3, 0, 5] |
| 5 | 9 | 5 | append | [-3, 0, 5, 9] |

Each value is looked at once and compared only with the last one kept: O(n) time. The answer holds k values, so the extra space is O(k), which is the size of the output.
