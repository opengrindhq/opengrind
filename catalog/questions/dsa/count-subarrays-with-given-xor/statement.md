You get a list of integers `arr` and an integer `target`. A subarray is one or more numbers that sit next to each other in the list. Count the subarrays whose numbers, XORed together, give exactly `target`, and return that count.

XOR compares two numbers in binary, digit by digit: the result has a 1 where the two digits differ and a 0 where they match. The XOR of a single number is the number itself.

Subarrays at different positions count separately, even when they hold the same numbers. If no subarray gives `target`, return 0.

<figure data-figure="question"></figure>

## Constraints

- `3 <= arr.length <= 50000`
- `0 <= target <= 10^9`
- `0 <= arr[i] <= 10^9`
