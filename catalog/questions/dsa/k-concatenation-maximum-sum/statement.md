You are given a list of integers `arr` and an integer `k`. The integers can be negative, zero or positive, and values can repeat. Make a longer list by writing `arr` out `k` times, one copy right after another.

A block is a run of neighboring values in the longer list. It may go from one copy into the next. It may also be empty, and the empty block has sum 0.

<figure data-figure="question"></figure>

Find the largest sum of any block. Return that sum modulo 10^9 + 7.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= k <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
