## Compare each index with index 0

Call the value at index 0 the reference. For every other index `i`, you want to know whether its value equals the reference. A single query does not tell you that directly, but two queries can.

Pick three indices that are neither 0 nor `i`. Ask one query on those three plus 0, and one on those three plus `i`. The two sets differ only in one position: 0 in the first, `i` in the second. If the values match, the number of ones in both sets is the same, so the results match. If the values differ, the count of ones changes by one, and the result (which is twice the distance of that count from 2) cannot stay the same. So equal results mean equal values.

The three shared indices are taken from 1 to 4 when `i` is among them, and from 1, 2 and 3 otherwise. The query indices are sorted before each call.

After one pass, count the matches with the reference. If more than half the array matches index 0, the answer is 0. If more than half differs, the answer is any index that differs, because all differing values are the other value. Otherwise the counts are tied and the answer is -1. This uses at most `2 * (n - 1)` queries: O(n) time, O(1) space.

On the first example, `reader = [1, 1, 0, 1, 0]`, the reference is 1. Index 1 matches, index 2 does not, index 3 matches, and index 4 does not. That is 3 matches out of 5, more than half, so the answer is index 0.
