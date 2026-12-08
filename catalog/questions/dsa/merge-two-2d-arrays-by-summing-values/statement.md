Two lists describe amounts for ids. Each list holds pairs `[id, value]`. Inside one list every id is unique, and the pairs are sorted by id in ascending order. The two lists are `nums1` and `nums2`.

Build one list of pairs, sorted by id in ascending order, using these rules:

- Every id that appears in either list appears in the result exactly once.
- An id's value in the result is the sum of its values in the two lists. If the id is missing from one list, count its value there as 0.

Return the result.

## Constraints

- `1 <= nums1.length, nums2.length <= 200`
- `nums1[i].length == nums2[j].length == 2`
- `1 <= id, value <= 1000` for every pair in both lists
- Ids are unique within each list, and each list is sorted by id in strictly ascending order.
