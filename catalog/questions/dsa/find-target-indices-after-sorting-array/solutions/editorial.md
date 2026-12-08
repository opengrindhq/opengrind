## Sort and scan

Make a sorted copy of the list. Walk the copy from the start, and collect every position whose value equals the target. The positions come out in increasing order, so no extra sorting is needed.

Sorting costs O(n log n) time and the copy costs O(n) space. With at most 100 values this is quick, but the sort does more work than the question needs.

## Count the smaller values and the copies

Sorting only decides where each value lands. Count two things from the original list in one pass: how many values are smaller than the target, and how many equal it.

After sorting, every smaller value comes first, so the copies of the target start at position `below`. They fill the next `equal` positions. The answer is the range from `below` up to `below + equal`, not counting the end.

This is O(n) time and O(1) extra space apart from the output.

On `[6, 4, 4, 9, 1, 4]` with target 4: one value is smaller (the 1), so `below = 1`. Three values equal 4, so `equal = 3`. The answer is positions 1, 2 and 3. The sorted list `1, 4, 4, 4, 6, 9` agrees.
