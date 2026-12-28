You are given a list of integers, `arr`, and an integer `k`. Return the `k` strongest values in `arr`, in any order.

Strength is measured from the **centre** of the list. To find the centre, sort a copy of the list and take the value at position `(n - 1) // 2`. Here `n` is the length, positions count from 0, and `//` rounds down. When `n` is even, that is the lower of the two middle values.

- The farther a value is from the centre, above or below, the stronger it is.
- If two values are the same distance from the centre, the bigger one is stronger.

<figure data-figure="question"></figure>

Values can repeat, and each copy counts as a value of its own.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^5 <= arr[i] <= 10^5`
- `1 <= k <= arr.length`
