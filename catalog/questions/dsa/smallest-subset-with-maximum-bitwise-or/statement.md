You are given an array `arr` of `N` non-negative integers. Take any subset of its elements, chosen by position, and OR their values together. The OR of a subset is the bitwise OR of its values, and the empty subset has OR 0.

Find the largest OR that any subset can reach. Among all subsets that reach that largest OR, find the one with the fewest elements, and return how many elements it has. If the largest OR is 0, the empty subset qualifies, so the answer is 0.

## Constraints

- `1 <= N <= 10^4`
- `0 <= arr[i] <= 10^3`
