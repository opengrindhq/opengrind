## Find every matching run, then try every pair

Start at each index and extend the run to the right, adding values, until the sum reaches or passes the target. Each run that hits the target exactly goes on a list. Then compare every pair of listed runs, keep the pairs that do not share a position, and take the smallest total length.

Listing the runs takes O(n^2) time, and pairing them takes O(m^2), where m is the number of runs found. Space is O(m). With 100,000 values this is far too slow.

## Shortest run so far, then pair it with the next run

Because every value is positive, the run that ends at a given index with the target sum is unique. A sliding window finds it: add the new value on the right, and move the left end forward while the sum is above the target. If the sum now equals the target, that window is the one run ending here.

The first pass records, for each index, the shortest such run that ends at or before it. The second pass finds each run again. For a run that starts at index s, the best partner is the recorded shortest run that ends at or before index s - 1, since that run finishes before this one starts. The answer is the smallest sum of the two lengths. Time is O(n), space O(n).

Walkthrough on example 3, arr = [1, 5, 2, 3, 1, 1, 3], target 8. The first run is [1, 5, 2] at indices 0 to 2, length 3, so the record is 3 from index 2 onward. The second run is [3, 1, 1, 3] at indices 3 to 6, length 4. It starts at index 3, so the best record ending by index 2 is 3. The total is 4 + 3 = 7.
