You are given two sorted arrays of integers, `first` and `second`. Rearrange their values so that the smallest values of both arrays together fill `first`, and the rest fill `second`. Each array keeps its length, and both must end up sorted in non-decreasing order.

<figure data-figure="question"></figure>

Values may repeat, within one array or across both.

Change the two arrays themselves, and return nothing. Use no extra arrays, and do not call a built-in sort. The tests check only the final contents of `first`, but `second` must still end up as described.

## Constraints

- `1 <= first.length <= 20000`
- `1 <= second.length <= 20000`
- `-10^9 <= first[i] <= 10^9` and `-10^9 <= second[i] <= 10^9`
- Both arrays are sorted in non-decreasing order before the call.
- Use O(1) extra space.
