## Sequential XOR propagation

The encoding process sets `encoded[i] = arr[i] ^ arr[i + 1]`.

Because XOR is self-inverting (that is, `a ^ b = c` implies `b = a ^ c`), we can isolate `arr[i + 1]` by XORing both sides with `arr[i]`:

`arr[i + 1] = arr[i] ^ encoded[i]`

We are given `arr[0] = first`. Knowing `arr[0]` allows us to find `arr[1] = arr[0] ^ encoded[0]`. From `arr[1]`, we can compute `arr[2] = arr[1] ^ encoded[1]`, and continue iteratively until all `n` elements are recovered.

### Walkthrough

Consider `encoded = [2, 5, 1]` with `first = 3` (Example 1):
1. Place the initial element: `arr = [3]`.
2. For `encoded[0] = 2`: `arr[1] = 3 ^ 2 = 1`. Array becomes `[3, 1]`.
3. For `encoded[1] = 5`: `arr[2] = 1 ^ 5 = 4`. Array becomes `[3, 1, 4]`.
4. For `encoded[2] = 1`: `arr[3] = 4 ^ 1 = 5`. Array becomes `[3, 1, 4, 5]`.

All elements are uniquely reconstructed in a single pass.

### Complexity

- Time: O(n), where `n` is the length of the original array (one more than `encoded`). We do one constant-time XOR operation per element.
- Space: O(1) auxiliary space beyond the output array of length `n`.
