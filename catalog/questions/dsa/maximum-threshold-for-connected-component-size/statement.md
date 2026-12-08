You are given `N` cities. City `i` has size `sizes[i]`. There are `M` undirected train links, where `M` is the length of `edges`. Link `j` joins cities `edges[j][0]` and `edges[j][1]`, both 0-based. A link may repeat, and both ends may be the same city.

For a threshold `X`, remove every city whose size is less than `X`, together with all its links. A group is a set of cities that can all reach each other through the links that remain. A single city on its own is a group of size 1.

Return the largest integer threshold `X` such that some group left after the removal has at least `K` cities. If no threshold works, return `-1`.

## Constraints

- `1 <= N <= 10^5`
- `0 <= M <= 2 * 10^5`
- `1 <= sizes[i] <= 10^9`
- `1 <= K <= 10^5` (K may be larger than `N`, in which case the answer is `-1`)
- `0 <= edges[j][0]`, `edges[j][1]` < `N`
