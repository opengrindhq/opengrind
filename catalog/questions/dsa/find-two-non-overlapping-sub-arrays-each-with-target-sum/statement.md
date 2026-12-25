You are given a list `arr` of positive integers and a positive integer `target`. Values may repeat.

A run is one or more numbers that sit next to each other in `arr`. Find two runs that each add up to exactly `target`. They must not share any position, but one may start right after the other ends.

<figure data-figure="question"></figure>

Return the smallest possible total length of the two runs. If there is no such pair, return -1.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 1000`
- `1 <= target <= 10^8`
