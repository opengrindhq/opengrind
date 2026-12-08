## Compare every pair

Check each value in `nums1` against each value in `nums2`. Every equal pair is a common value, so keep the smallest one. This is correct and simple, but with 100,000 values in each list it means about 10 billion comparisons: O(n × m) time, O(1) space.

## Walk both lists

Both lists are sorted, so the first equal pair you reach is the smallest common value. Keep one position in each list, starting at the front.

- If the two values are equal, that value is common, and nothing smaller can be common. Return it.
- If the value in `nums1` is smaller, no later value in `nums2` can match it, because `nums2` only goes up from here. Move past it in `nums1`.
- Otherwise, move past the smaller value in `nums2`.

If either list runs out, no common value is left, so return -1.

On the first example, `nums1 = [4, 7, 9, 12]` and `nums2 = [2, 7, 8, 12, 15]`:

| nums1 position | value | nums2 position | value | Action |
|---|---|---|---|---|
| 0 | 4 | 0 | 2 | 4 is bigger, so move past 2 in nums2 |
| 0 | 4 | 1 | 7 | 4 is smaller, so move past 4 in nums1 |
| 1 | 7 | 1 | 7 | equal, so return 7 |

Each step moves one position forward, so there are at most n + m steps: O(n + m) time, O(1) space.
