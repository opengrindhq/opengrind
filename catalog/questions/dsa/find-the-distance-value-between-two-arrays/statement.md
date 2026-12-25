You are given two integer arrays, `arr1` and `arr2`, and an integer `d`. Neither array has to be in order, and numbers can repeat.

A value `x` in `arr1` is **clear** when every entry `y` in `arr2` is more than `d` away from it: `|x - y| > d`. A gap of exactly `d` is not enough.

Return the **distance value**: how many values in `arr1` are clear. Each position counts on its own, so two equal values can both be clear.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr1.length, arr2.length <= 500`
- `-1000 <= arr1[i], arr2[j] <= 1000`
- `0 <= d <= 100`
