## Try every combination

Pick one value from each list in every way and check whether the four add to zero. With lists of length n there are n⁴ combinations, which is about 1.6 billion at n = 200. Correct, but far too slow.

## Count the sums of two lists

Split the four lists into two halves. Count how often each sum of one value from `nums1` and one from `nums2` occurs, and store the counts in a map. Then, for each sum of one value from `nums3` and one from `nums4`, the first half must add to its negation. Add the stored count for that negation. Each second-half sum adds all the first-half tuples that finish it.

This takes n² steps to build the counts and n² lookups: O(n²) time and O(n²) space for the map in the worst case.

Walk through `nums1 = [1, -1]`, `nums2 = [-1, 1]`, `nums3 = [0]`, `nums4 = [0]`. The first half gives the sums 0, 2, -2 and 0, so the map holds 0 twice, 2 once and -2 once. The second half gives the sum 0 once. Its negation is 0, which has count 2, so the answer is 2.
