You have two arrays, `nums1` and `nums2`, of the same length. You may rearrange `nums2` in any order. Then pair each `nums1[i]` with the value at position `i` of the rearranged `nums2`.

The XOR sum is the total of `nums1[i]` XOR `nums2[i]` over every position `i`, where XOR is the bitwise exclusive-or of two numbers.

Return the smallest XOR sum you can reach by rearranging `nums2`.

## Constraints

- `nums1.length == nums2.length`
- `1 <= nums1.length <= 14`
- `0 <= nums1[i], nums2[i] <= 10^7`
