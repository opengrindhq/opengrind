You are given an integer array `nums` and a positive integer `size`.

Split `nums` into consecutive chunks. Each chunk holds `size` elements, taken in their original order. The last chunk holds whatever is left, so it may be shorter than `size`. When the length of `nums` is an exact multiple of `size`, every chunk is full and there is no empty chunk at the end.

Return the list of chunks, in order. If `nums` is empty, return an empty list.

Do not modify `nums`. The tests check only the returned list.

## Constraints

- `0 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= size <= 10^5`
