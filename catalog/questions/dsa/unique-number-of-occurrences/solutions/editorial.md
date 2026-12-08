## Count each value by scanning

For each distinct value, count how many times it appears in the list with a full scan. Then check whether any two of those counts are equal: if the set of counts is smaller than the list of counts, two values share a count.

This is correct and O(n²) time. At 1000 values it is about a million steps, which is fine. It does more work than needed.

## Sort, then count the runs

Sort the list so equal values sit next to each other. Each run of equal values is one value's count. Collect the run lengths and check them for repeats.

This is O(n log n) time and O(n) space.

## Count with a map, then check the counts

Walk the list once. For each value, add one to its count in a map. When the walk ends, the map holds one count per distinct value. The answer is `true` when no two counts are equal, which you can check by putting the counts in a set and comparing its size to the number of counts.

On `arr = [4, 4, 4, 7]`, the map ends with `4 → 3` and `7 → 1`. The counts are `3` and `1`, the set has two entries, and there are two counts, so the answer is `true`.

This is O(n) time and O(n) space. Negative values are fine because the map is keyed by the value itself.
