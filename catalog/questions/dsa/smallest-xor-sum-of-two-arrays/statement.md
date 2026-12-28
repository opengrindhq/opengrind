You have two arrays of integers, `nums1` and `nums2`, of the same length. You may rearrange `nums2` into any order.

Then pair each `nums1[i]` with the value now at position `i` of `nums2`. The XOR sum is the total of `nums1[i] XOR nums2[i]` over all positions.

XOR compares two numbers in binary, bit by bit. A bit of the result is 1 where the two bits differ, and 0 where they match. So 3 XOR 6 is `0011` XOR `0110` = `0101`, which is 5.

Return the smallest XOR sum you can reach.

The picture shows the first example, with each number beside its four bits.

<figure data-figure="question"></figure>

## Constraints

- `nums1.length == nums2.length`
- `1 <= nums1.length <= 14`
- `0 <= nums1[i], nums2[i] <= 10^7`
- Values may repeat, within an array or across both
