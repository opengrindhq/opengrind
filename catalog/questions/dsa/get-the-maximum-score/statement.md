You are given two lists, `nums1` and `nums2`. Each holds distinct positive integers in strictly increasing order.

A path starts at the first number of either list and reads forward, one number at a time. When it reads a number that is also in the other list, it may jump to that number there and carry on from it. It may jump any number of times, or never. The path ends when it has read the last number of the list it is on.

The score of a path is the sum of the numbers it reads. A shared number counts once, even when the path jumps there.

<figure data-figure="question"></figure>

Find the largest score any path can have. Return that score modulo `1000000007`.

## Constraints

- `1 <= nums1.length, nums2.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^7`
- `nums1` and `nums2` are strictly increasing.
