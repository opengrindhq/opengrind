## Count each value

For each value, count how many times it appears in the list. The value with a count of one is the answer. Counting is correct, because the single value is the only one that appears once.

Each count scans the whole list, so this is O(n²) time and O(1) extra space. With 100,000 values it is far too slow.

## Walk the pairs

Look at positions 0 and 1, then 2 and 3, and so on. Until the single value is reached, each pair matches. The first pair that does not match holds the single value. If every pair matches, the single value is the last one.

This is O(n) time and O(1) space. It is correct and quick for this size, but the statement asks for O(log n), so it does not meet the requirement.

## Binary search over the pairs

Every pair starts on an even position before the single value and on an odd position after it. So at any position, the pair structure tells you which side of the single value you are on.

Take the middle position. If it is odd, move it down by one so it starts a pair. Compare it with the next value. If they match, the single value is further right, so drop the left half, skipping the pair. If they don't match, the single value is at this position or to the left.

On `[4, 4, 6, 6, 9, 9, 12]` the range is 0 to 6. The middle is 3, which is odd, so it moves to 2; `nums[2]` and `nums[3]` are both 6, so the range starts at 4. The middle is 5, which is odd, so it moves to 4; `nums[4]` and `nums[5]` are both 9, so the range starts at 6. Now the range is one position, which holds 12.

Each step halves the range: O(log n) time and O(1) space.
