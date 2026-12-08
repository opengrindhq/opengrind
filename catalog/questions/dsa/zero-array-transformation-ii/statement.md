You have an array `nums` and a list of operations, given as `queries`. Each operation has the form `[l, r, val]`.

The operations are used one after another, starting with the first. An operation picks the stretch of positions from `l` to `r`, both included, and lets every position in that stretch drop by an amount that is at least 0 and at most `val`. The amount can differ from one position to the next.

Call an array flat when every entry in it is 0. Find the least number `k` (where `k` may be 0) such that, after the first `k` operations, the drops can be arranged to leave `nums` completely flat. If no value of `k` works, the answer is `-1`.

## Constraints

- The array holds at least 1 and at most 100,000 elements.
- Each element is between 0 and 500,000.
- There are between 1 and 100,000 operations, and each one has exactly three numbers.
- Each operation's stretch starts at a valid position and does not end before it starts, and stays inside the array.
- Each operation's value is between 1 and 5.
