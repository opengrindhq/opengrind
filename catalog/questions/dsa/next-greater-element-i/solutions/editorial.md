## Scan to the right for each value

For each value in nums1, find where it sits in nums2. Then walk right until a larger value appears, and that value is the answer. If the walk reaches the end, the answer is -1. This is correct, and it is short. It takes O(n · m) time for n values in nums1 and m values in nums2, since each scan can run to the end of nums2. It needs O(1) extra space. At the limits of a thousand values in each list, that is about a million steps, which is fast enough, so the brute force is a fine answer here.

## One pass with a monotonic stack

Walk nums2 once, from left to right. Keep a list of values that are still waiting for a larger one. The list stays in decreasing order from bottom to top. When a new value arrives, it is the next greater element of every waiting value smaller than it. Those are always on top, so pop them, record the new value as their answer, and keep popping until the top is larger. Then push the new value.

Every value is pushed once and popped at most once, so the pass takes O(m) time. Reading the answers for nums1 takes O(n) more, and the map needs O(m) space.

Walk through example-1, nums1 = [6, 2] and nums2 = [2, 5, 6, 9, 7]. The value 2 waits first. Then 5 arrives and settles 2, so 2 is answered with 5. Then 6 arrives and settles 5. Then 9 settles 6. The value 7 is smaller than 9, so it waits. The answers are 9 for 6 and 5 for 2, giving [9, 5].
