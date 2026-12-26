You are given an array `arr` of positive integers. One merge takes two neighbouring values and replaces them with their sum, so the array gets one value shorter.

<figure data-figure="question"></figure>

Return the fewest merges that make the array a palindrome: it reads the same from left to right and from right to left. An array with one value is already a palindrome.

Values can repeat. A sum can pass the 32-bit range, so keep sums in 64-bit integers.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
