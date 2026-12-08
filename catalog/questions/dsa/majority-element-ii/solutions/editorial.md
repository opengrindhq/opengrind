## Count each value

For every distinct value, count its copies in the list. Keep the values whose count is more than a third of the list length. Checking the threshold as `3 × count > n` avoids fractions. The count for one value is a full scan, and there can be up to `n` distinct values: O(n²) time, O(n) space for the set.

## Sort, then scan runs

Once the list is sorted, equal values sit side by side. Walk the runs and keep each run longer than a third. That is O(n log n) time for the sort, O(n) space for the sorted copy.

## Count with a map

One pass can count every value into a map, and then the map gives each count directly. That is O(n) time and O(n) space, since the map can hold up to `n` entries.

## Two candidates and votes

Fewer than three values can each fill more than a third of the list. Three such values would need more than the whole list. So the scan only has to track two candidates. Each candidate holds a vote count. A value matching a candidate adds a vote. A new value takes an empty slot, or, when both slots hold votes, it cancels one vote from each. Values that cancel out cannot be the answer. The two candidates left are the only possible answers, so count each one again to confirm. That is O(n) time and O(1) extra space.

On the first example, `nums = [5, 1, 5, 2, 5, 1, 1]`, the scan ends with candidates 5 (two votes) and 1 (two votes). Counting again gives three copies of each, and 3 × 3 > 7, so both are kept.
