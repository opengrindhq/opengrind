You are given an array `arr` of `N` positive integers. In one operation, you pick one element and change it in one of four ways: add a number to it, subtract a number from it, multiply it by a number, or divide it by a number. You choose the number each time.

An element must stay an integer after every operation, though it may become zero or negative. You can't divide by zero.

Return the minimum number of operations needed to make every element of the array equal. If they are all equal already, return `0`.

## Constraints

- `1 <= N <= 10^5`
- `1 <= arr[i] <= 10^5`
