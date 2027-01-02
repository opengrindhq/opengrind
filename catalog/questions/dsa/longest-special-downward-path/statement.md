You are given a tree with `n` nodes, numbered `0` to `n - 1`. Node `0` is the root. Each of the `n - 1` edges is `[u, v, length]`: it joins nodes `u` and `v`, in either order, and has a positive length. Node `i` holds the value `nums[i]`.

A **downward path** starts at any node and goes from parent to child, ending at any node below it. Its length is the sum of its edge lengths. A single node is also a downward path, of length 0.

A downward path is **special** when both of these hold:

- No value is on it three times or more.
- At most one value is on it twice.

<figure data-figure="question"></figure>

Return `[longest, fewest]`. `longest` is the greatest length of any special downward path. `fewest` is the smallest number of nodes on a special downward path of that length.

## Constraints

- `2 <= n <= 5 * 10^4`
- `edges.length == n - 1`
- `0 <= u, v < n`
- `1 <= length <= 10^3`
- `nums.length == n`
- `0 <= nums[i] <= 5 * 10^4`
- The edges form a tree.
