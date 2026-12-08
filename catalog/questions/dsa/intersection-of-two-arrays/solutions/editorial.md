## Scan for each value

Take each value of `nums1` and check whether `nums2` has it by scanning `nums2` from the start. If it does, and the value isn't in the answer yet, add it. This is correct and simple to write. For lists of length n and m it takes O(n × m) time, and the answer takes O(k) space.

With lists of 1,000 numbers each, that can be a million comparisons. That is fine at this size, but the work repeats: the same scan runs again for every copy of a value.

## Build a lookup set

Put the values of `nums1` in a set. A set answers "is this value here?" in about one step. Then walk `nums2` once. For each value that is in the set, add it to the answer, unless it is already there. Since we never add a value twice, the answer has no repeats.

The time is O(n + m) and the extra space is O(n + m), the same as the input.

Here is the walk through the first example, `nums1 = [7, 3, 3, 10]` and `nums2 = [3, 10, 12]`:

| Step | Value from nums2 | In the set? | Answer so far |
|---|---|---|---|
| 1 | 3 | yes | [3] |
| 2 | 10 | yes | [3, 10] |
| 3 | 12 | no | [3, 10] |

The set holds {7, 3, 10}. The answer is [3, 10], in any order.
