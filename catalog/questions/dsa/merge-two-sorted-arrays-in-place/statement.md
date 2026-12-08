You are given two sorted arrays of integers, `first` and `second`. Rearrange their values in place so that every value in `first` is at most every value in `second`. The smallest values of both arrays together must end up in `first`, and the rest in `second`. Each array keeps its original length, and both must stay sorted in non-decreasing order.

Change the two arrays themselves. The function returns nothing. The tests check only the final contents of `first`; `second` must still end up as described, but the tests do not check it directly. Use no extra arrays, and do not call a built-in sort.

## Constraints

- `1 <= first.length <= 20000`
- `1 <= second.length <= 20000`
- `-10^9 <= first[i] <= 10^9` and `-10^9 <= second[i] <= 10^9`
- Both arrays are sorted in non-decreasing order before the call.
- Use O(1) extra space.
