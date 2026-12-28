You are given two arrays of non-negative integers, `arr1` and `arr2`.

Pair each number of `arr1` with each number of `arr2`, and take the bitwise AND of each pair. AND is written `&` in most languages. It keeps a binary digit as 1 only where both numbers have a 1.

Return the bitwise XOR of all those results. XOR is written `^`. It gives a binary digit of 1 only where the two numbers differ. The order of the XORs makes no difference.

The arrays can have different lengths. Numbers can repeat, and equal numbers at different positions make separate pairs.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr1.length, arr2.length <= 10^5`
- `0 <= arr1[i], arr2[j] <= 10^9`
