You are given two arrays of integers, `a` and `b`, and an integer `k`. Each array is sorted from smallest to largest, and values can repeat.

Imagine merging the two arrays into one sorted array. Return its `k`th element, counting from 1. So `k` = 1 asks for the smallest value. A value that appears more than once is counted each time.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length, b.length <= 10^4`
- `0 <= a[i], b[i] < 10^9`
- `1 <= k <= a.length + b.length`
