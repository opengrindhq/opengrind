## Test every position

For each position, check that the values to its left rise strictly and the values to its right fall strictly. The first position that passes is the peak. The check is exact, so the first match is the answer.

Each check scans the list, so the whole search is O(n²) time and O(1) extra space. With 100,000 values it is far too slow.

## Stop at the first fall

A mountain rises up to its peak and falls after it. Walk from the left and stop at the first position whose value is higher than the next one. That position is the peak.

This is O(n) time and O(1) space. It is correct and quick for this size, but the statement asks for O(log n), so it does not meet the requirement.

## Binary search on the slope

At any position before the peak, the next value is higher. At any position after the peak, the next value is lower. So one comparison with the right neighbour tells you which side of the peak you are on.

Keep a low and a high position, starting at the ends. At the middle, if the next value is higher, the peak is strictly to the right, so move the low bound past the middle. Otherwise the peak is at the middle or to the left, so move the high bound to the middle. Stop when the two meet.

On `[1, 3, 5, 4, 2]`, the range is 0 to 4. The middle is 2: `arr[2]` is 5 and `arr[3]` is 4, so it is falling and the range becomes 0 to 2. The middle is 1: `arr[1]` is 3 and `arr[2]` is 5, so it is rising and the range becomes 2 to 2. The answer is 2.

Each step halves the range: O(log n) time and O(1) space.
