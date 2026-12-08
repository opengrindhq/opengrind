Take an array of positive integers. In one operation, pick two neighbouring elements and replace them with one element equal to their sum. The array gets one element shorter.

Return the fewest operations needed to make the array a palindrome, meaning it reads the same from left to right and from right to left. An array with one element is already a palindrome. A merged value can grow past 10^9, so keep sums in 64-bit integers.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
