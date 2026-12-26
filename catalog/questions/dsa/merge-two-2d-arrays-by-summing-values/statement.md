You have two lists of pairs, `nums1` and `nums2`. Each pair is `[id, value]`. Inside one list, no id appears twice, and the pairs are sorted by id from smallest to largest.

Merge the two lists into one list of `[id, value]` pairs:

- Every id from either list appears exactly once.
- If an id is in both lists, its value is the sum of its two values. If it is in only one list, it keeps its value.
- The pairs are sorted by id from smallest to largest.

<figure data-figure="question"></figure>

Return the merged list.

## Constraints

- `1 <= nums1.length, nums2.length <= 200`
- Each pair has exactly two numbers: `nums1[i].length == 2` and `nums2[i].length == 2`.
- `1 <= id, value <= 1000`
- In each list, the ids are strictly increasing.
