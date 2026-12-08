Picture a line of `n` posts, numbered from 0. Post `i` has a value `arr[i]`. You begin at post 0 and want to reach post `n - 1`.

Each hop goes strictly forward: from post `i` you may land on any post `j` where `i < j` and `j - i` is at most `k`. A hop from `i` to `j` costs the gap between their values, meaning the absolute value of `arr[j] - arr[i]`.

Find the smallest total cost of any sequence of hops that starts at post 0 and ends at post `n - 1`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= k <= n`
- `0 <= arr[i] <= 10^4`
