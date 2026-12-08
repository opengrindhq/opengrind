You are given an array of integers `nums` of length `n`. Split it into one or more pieces. Each piece is a contiguous run of elements, and every element belongs to exactly one piece.

The cost of a piece that runs from index `l` to index `r` is found by walking through it with alternating signs: the element at `l` counts with a plus, the element after it with a minus, then plus again, and so on. The sign of the element at `r` is plus when `r - l` is even and minus when it is odd. In short, the cost is `nums[l] - nums[l+1] + nums[l+2] - ...`, where every element's sign depends on its place inside its own piece.

Return the largest total cost you can reach by splitting the array in any way. Keeping the whole array as one piece is allowed.

## Constraints

- `1 <= n <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
