You have two arrays of integers, `current` and `desired`. Values can repeat, and the two arrays can have different lengths.

One operation takes the last element out of `current` and puts it back at any position of `current`, the end included.

<figure data-figure="question"></figure>

Return the fewest operations that turn `current` into `desired`. If no sequence of operations can do it, return -1.

## Constraints

- `1 <= current.length <= 10^5`
- `1 <= desired.length <= 10^5`
- `-10^9 <= current[i] <= 10^9`
- `-10^9 <= desired[i] <= 10^9`
