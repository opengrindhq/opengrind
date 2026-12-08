Each dish has a deliciousness score. `deliciousness[i]` is the score of dish `i`.

A meal is any two different dishes, taken together. A meal is good when the sum of its two scores is a power of two. The powers of two are 1, 2, 4, 8, and so on.

Count the good meals. Two dishes at different positions make different meals, even when their scores are equal. A meal is counted once, whatever order its dishes are listed in. Return the count modulo 10^9 + 7.

## Constraints

- `1 <= deliciousness.length <= 10^5`
- `0 <= deliciousness[i] <= 2^20`
