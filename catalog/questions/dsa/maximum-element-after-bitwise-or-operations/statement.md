You are given an array `a` of `n` positive integers, indexed from 0. Values may repeat.

In one operation, pick an index `i` with `2 <= i <= n - 1` and set `a[i]` to `a[i] | a[i - 2]`. Here `|` is bitwise OR: a bit of the result is 1 when it is 1 in either number.

You may do any number of operations, including none, in any order. Later operations use the changed values. Return the largest value that any element can hold.

The picture shows the first example, with each number in binary on the right.

<figure data-figure="question"></figure>

An array of one or two elements allows no operation, so the answer is its largest element.

## Constraints

- `1 <= n <= 10^5`
- `1 <= a[i] <= 2^30`
