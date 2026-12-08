## Scan the other list for each id

Take each pair from the first list and search the second list for the same id. If it is there, add its value. Then add the ids that only the second list has, and sort the result.

Every match is found, so the answer is right. Each id in the first list costs a full scan of the second list: O(n × m) time, O(n + m) space for the result.

## Walk both lists together

Both lists are sorted by id, so one index into each list is enough. Compare the two ids at the fronts:

- Same id: write the sum and move both indexes.
- First id is smaller: nothing in the second list can match it, so write it and move the first index.
- Second id is smaller: do the same for the second list.

When one list runs out, the rest of the other list is already in order, so copy it over. Each step moves one index forward, so the work is O(n + m) time. The output is the only extra space.

Walk-through with `nums1 = [[1,5],[3,2]]` and `nums2 = [[2,4],[3,1],[7,9]]`:

| First front | Second front | Action | Written |
|---|---|---|---|
| id 1 | id 2 | first is smaller | [1,5] |
| id 3 | id 2 | second is smaller | [2,4] |
| id 3 | id 3 | same id | [3,3] |
| end | id 7 | first list done, copy the rest | [7,9] |

The limits are small (200 pairs per list), so the scan approach is also fast enough. The walk is the one to aim for, because it reads each pair once.
